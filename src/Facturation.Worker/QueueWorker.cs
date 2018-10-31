using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Amazon.SQS;
using Amazon.SQS.Model;
using Facturation.Data;
using Facturation.Domain;
using Facturation.Infrastructure;
using Facturation.Infrastructure.Audit;
using Facturation.Infrastructure.Messaging;
using Facturation.Infrastructure.Search;
using Facturation.Infrastructure.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Facturation.Worker
{
    internal class QueueWorker : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IConfiguration _configuration;
        private readonly AwsOptions _options;
        private readonly IAmazonSQS _sqs;
        private readonly ILogger<QueueWorker> _logger;
        private string _queueUrl;

        public QueueWorker(IServiceProvider serviceProvider, IConfiguration configuration, AwsOptions options, IAmazonSQS sqs, ILogger<QueueWorker> logger)
        {
            _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _options = options ?? throw new ArgumentNullException(nameof(options));
            _sqs = sqs ?? throw new ArgumentNullException(nameof(sqs));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using (IServiceScope scope = _serviceProvider.CreateScope())
            {
                await InitializeAwsResourcesAsync(scope.ServiceProvider).ConfigureAwait(false);
                ConfigureRepositoryFactory(_configuration, scope.ServiceProvider);
            }

            if (string.IsNullOrEmpty(_options.SqsQueueUrl))
            {
                _logger.LogWarning("Amazon SQS non configure. Le worker se met en attente.");
                await Task.Delay(Timeout.Infinite, stoppingToken);
                return;
            }

            _queueUrl = _options.SqsQueueUrl;
            _logger.LogInformation("Facturation.Worker demarre.");

            while (!stoppingToken.IsCancellationRequested)
            {
                ReceiveMessageResponse response = await _sqs.ReceiveMessageAsync(new ReceiveMessageRequest
                {
                    QueueUrl = _queueUrl,
                    MaxNumberOfMessages = 1,
                    WaitTimeSeconds = 10
                }).ConfigureAwait(false);

                if (response.Messages.Count == 0)
                {
                    await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken).ConfigureAwait(false);
                    continue;
                }

                using (IServiceScope scope = _serviceProvider.CreateScope())
                {
                    ISearchIndexer searchIndexer = scope.ServiceProvider.GetRequiredService<ISearchIndexer>();
                    IEventPublisher eventPublisher = scope.ServiceProvider.GetRequiredService<IEventPublisher>();
                    IAuditWriter auditWriter = scope.ServiceProvider.GetRequiredService<IAuditWriter>();
                    FactureRepository repository = RepositoryFactory.CreateFactureRepository();

                    foreach (Message message in response.Messages)
                    {
                        try
                        {
                            await ProcessMessageAsync(message, repository, searchIndexer, eventPublisher, auditWriter).ConfigureAwait(false);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Erreur traitement message");
                        }
                        finally
                        {
                            await _sqs.DeleteMessageAsync(_queueUrl, message.ReceiptHandle).ConfigureAwait(false);
                        }
                    }
                }
            }
        }

        private static void ConfigureRepositoryFactory(IConfiguration configuration, IServiceProvider serviceProvider)
        {
            var options = new FacturationOptions();
            configuration.GetSection("Facturation").Bind(options);

            if (string.IsNullOrEmpty(options.Provider))
            {
                options.Provider = configuration["FACTURATION_PROVIDER"];
            }

            if (string.IsNullOrEmpty(options.Database))
            {
                options.Database = configuration["FACTURATION_DBNAME"];
            }

            if (string.IsNullOrEmpty(options.ConnectionString))
            {
                options.ConnectionString = configuration["FACTURATION_CONNECTIONSTRING"];
            }

            if (string.IsNullOrEmpty(options.ConnectionString) && !string.IsNullOrEmpty(options.ConnectionStringSecretName))
            {
                var secretProvider = serviceProvider.GetService<ISecretProvider>();
                if (secretProvider != null)
                {
                    options.ConnectionString = secretProvider.GetSecretAsync(options.ConnectionStringSecretName).GetAwaiter().GetResult();
                }
            }

            if (string.Equals(options.Provider, "InMemory", StringComparison.OrdinalIgnoreCase))
            {
                string databaseName = string.IsNullOrEmpty(options.Database) ? "Facturation" : options.Database;
                RepositoryFactory.ConfigureInMemory(databaseName);
                return;
            }

            if (string.IsNullOrEmpty(options.ConnectionString))
            {
                throw new InvalidOperationException("Configurer Facturation:ConnectionString ou Facturation:Provider=InMemory avant de lancer le worker.");
            }

            RepositoryFactory.Configure(options.ConnectionString);
        }

        private static async Task InitializeAwsResourcesAsync(IServiceProvider serviceProvider)
        {
            var initializables = serviceProvider.GetServices<IAwsInitializable>();
            foreach (IAwsInitializable initializable in initializables)
            {
                await initializable.InitializeAsync().ConfigureAwait(false);
            }
        }

        private static async Task ProcessMessageAsync(Message message, FactureRepository repository, ISearchIndexer searchIndexer, IEventPublisher eventPublisher, IAuditWriter auditWriter)
        {
            if (message == null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            string json;
            try
            {
                json = Encoding.UTF8.GetString(Convert.FromBase64String(message.Body));
            }
            catch (FormatException)
            {
                json = message.Body;
            }
            JObject content = JObject.Parse(json);
            string type = content.Value<string>("type");

            switch (type)
            {
                case "facture-changed":
                case "recalculate-total":
                {
                    string numero = content.Value<string>("factureNumero");
                    Facture facture = repository.GetByNumero(numero);
                    if (facture != null)
                    {
                        await searchIndexer.IndexFactureAsync(facture).ConfigureAwait(false);
                        var payload = new { facture.Numero, facture.TotalHT };
                        await eventPublisher.PublishAsync("InvoiceProcessed", JsonConvert.SerializeObject(payload)).ConfigureAwait(false);
                        await auditWriter.WriteAsync("factures-worker", new { type = "InvoiceProcessed", factureNumero = facture.Numero, facture.TotalHT }).ConfigureAwait(false);
                    }
                    break;
                }
                case "facture-deleted":
                {
                    string numero = content.Value<string>("factureNumero");
                    await searchIndexer.DeleteFactureAsync(numero).ConfigureAwait(false);
                    await auditWriter.WriteAsync("factures-worker", new { type = "InvoiceRemovedFromSearch", factureNumero = numero }).ConfigureAwait(false);
                    break;
                }
                case "invoice-attachment-uploaded":
                {
                    await auditWriter.WriteAsync("factures-worker", new
                    {
                        type = "AttachmentUploaded",
                        factureNumero = content.Value<string>("factureNumero"),
                        fichier = content.Value<string>("FileName")
                    }).ConfigureAwait(false);
                    break;
                }
                default:
                {
                    await auditWriter.WriteAsync("factures-worker", new { type = "UnknownMessage", payload = content }).ConfigureAwait(false);
                    break;
                }
            }
        }
    }
}
