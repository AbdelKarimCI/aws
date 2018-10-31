
using System;
using System.Collections.Generic;
using Amazon;
using Amazon.CloudWatchEvents;
using Amazon.DynamoDBv2;
using Amazon.S3;
using Amazon.SecretsManager;
using Amazon.SimpleNotificationService;
using Amazon.SQS;
using Facturation.Infrastructure.Audit;
using Facturation.Infrastructure.Messaging;
using Facturation.Infrastructure.Search;
using Facturation.Infrastructure.Security;
using Facturation.Infrastructure.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Facturation.Infrastructure.DependencyInjection
{
    public static class AwsServiceCollectionExtensions
    {
        public static IServiceCollection AddAwsInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            if (services == null)
            {
                throw new ArgumentNullException(nameof(services));
            }

            if (configuration == null)
            {
                throw new ArgumentNullException(nameof(configuration));
            }

            var options = new AwsOptions();
            configuration.GetSection("AWS").Bind(options);

            if (string.IsNullOrEmpty(options.Region))
            {
                options.Region = configuration["AWS_REGION"] ?? configuration["AWS_DEFAULT_REGION"];
            }

            services.AddSingleton(options);

            RegionEndpoint region = null;
            if (!string.IsNullOrEmpty(options.Region))
            {
                region = RegionEndpoint.GetBySystemName(options.Region);
            }

            ConfigureStorage(services, options, region);
            ConfigureQueue(services, options, region);
            ConfigureEvents(services, options, region);
            ConfigureSearch(services, options);
            ConfigureAudit(services, options, region);
            ConfigureSecrets(services, options, region);

            return services;
        }

        private static void ConfigureStorage(IServiceCollection services, AwsOptions options, RegionEndpoint region)
        {
            if (!string.IsNullOrEmpty(options.S3BucketName))
            {
                services.AddSingleton<IAmazonS3>(_ => region == null ? new AmazonS3Client() : new AmazonS3Client(region));
                services.AddSingleton<S3AttachmentStorage>(sp => new S3AttachmentStorage(
                    sp.GetRequiredService<IAmazonS3>(),
                    options.S3BucketName,
                    options.S3Prefix));
                services.AddSingleton<IAttachmentStorage>(sp => sp.GetRequiredService<S3AttachmentStorage>());
                services.AddSingleton<IAwsInitializable>(sp => sp.GetRequiredService<S3AttachmentStorage>());
            }
            else
            {
                services.AddSingleton<IAttachmentStorage, NullAttachmentStorage>();
            }
        }

        private static void ConfigureQueue(IServiceCollection services, AwsOptions options, RegionEndpoint region)
        {
            if (!string.IsNullOrEmpty(options.SqsQueueUrl))
            {
                services.AddSingleton<IAmazonSQS>(_ => region == null ? new AmazonSQSClient() : new AmazonSQSClient(region));
                services.AddSingleton<SqsQueueDispatcher>(sp => new SqsQueueDispatcher(
                    sp.GetRequiredService<IAmazonSQS>(),
                    options.SqsQueueUrl));
                services.AddSingleton<IQueueDispatcher>(sp => sp.GetRequiredService<SqsQueueDispatcher>());
                services.AddSingleton<IAwsInitializable>(sp => sp.GetRequiredService<SqsQueueDispatcher>());
            }
            else
            {
                services.AddSingleton<IQueueDispatcher, NullQueueDispatcher>();
            }
        }

        private static void ConfigureEvents(IServiceCollection services, AwsOptions options, RegionEndpoint region)
        {
            var publishers = new List<Func<IServiceProvider, IEventPublisher>>();

            if (!string.IsNullOrEmpty(options.SnsTopicArn))
            {
                services.AddSingleton<IAmazonSimpleNotificationService>(_ => region == null
                    ? new AmazonSimpleNotificationServiceClient()
                    : new AmazonSimpleNotificationServiceClient(region));

                publishers.Add(sp => new SnsTopicPublisher(
                    sp.GetRequiredService<IAmazonSimpleNotificationService>(),
                    options.SnsTopicArn));
            }

            if (!string.IsNullOrEmpty(options.CloudWatchEventSource))
            {
                services.AddSingleton<IAmazonCloudWatchEvents>(_ => region == null
                    ? new AmazonCloudWatchEventsClient()
                    : new AmazonCloudWatchEventsClient(region));

                publishers.Add(sp => new CloudWatchEventsPublisher(
                    sp.GetRequiredService<IAmazonCloudWatchEvents>(),
                    options.CloudWatchEventSource));
            }

            services.AddSingleton<IEventPublisher>(sp =>
            {
                var instances = new List<IEventPublisher>();
                foreach (Func<IServiceProvider, IEventPublisher> factory in publishers)
                {
                    instances.Add(factory(sp));
                }

                if (instances.Count == 0)
                {
                    return new NoopEventPublisher();
                }

                if (instances.Count == 1)
                {
                    return instances[0];
                }

                return new CompositeEventPublisher(instances.ToArray());
            });
        }

        private static void ConfigureSearch(IServiceCollection services, AwsOptions options)
        {
            if (!string.IsNullOrEmpty(options.CloudSearchDocumentEndpoint))
            {
                services.AddSingleton<ISearchIndexer>(_ => new CloudSearchIndexer(options.CloudSearchDocumentEndpoint));
            }
            else
            {
                services.AddSingleton<ISearchIndexer, NoopSearchIndexer>();
            }
        }

        private static void ConfigureAudit(IServiceCollection services, AwsOptions options, RegionEndpoint region)
        {
            if (!string.IsNullOrEmpty(options.DynamoDbAuditTable))
            {
                services.AddSingleton<IAmazonDynamoDB>(_ => region == null ? new AmazonDynamoDBClient() : new AmazonDynamoDBClient(region));
                services.AddSingleton<DynamoDbAuditWriter>(sp => new DynamoDbAuditWriter(
                    sp.GetRequiredService<IAmazonDynamoDB>(),
                    options.DynamoDbAuditTable));
                services.AddSingleton<IAuditWriter>(sp => sp.GetRequiredService<DynamoDbAuditWriter>());
                services.AddSingleton<IAwsInitializable>(sp => sp.GetRequiredService<DynamoDbAuditWriter>());
            }
            else
            {
                services.AddSingleton<IAuditWriter, NullAuditWriter>();
            }
        }

        private static void ConfigureSecrets(IServiceCollection services, AwsOptions options, RegionEndpoint region)
        {
            if (options.SecretsManagerSecretPrefix != null)
            {
                services.AddSingleton<IAmazonSecretsManager>(_ => region == null ? new AmazonSecretsManagerClient() : new AmazonSecretsManagerClient(region));
                services.AddSingleton<ISecretProvider>(sp => new SecretsManagerSecretProvider(
                    sp.GetRequiredService<IAmazonSecretsManager>(),
                    options.SecretsManagerSecretPrefix));
            }
            else
            {
                services.AddSingleton<ISecretProvider, NullSecretProvider>();
            }
        }
    }
}
