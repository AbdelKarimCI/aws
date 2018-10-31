using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Amazon.SQS;
using Amazon.SQS.Model;

namespace Facturation.Infrastructure.Messaging
{
    /// <summary>
    /// Implementation basee sur Amazon SQS (modele file d'attente).
    /// </summary>
    public class SqsQueueDispatcher : IQueueDispatcher, IAwsInitializable
    {
        private readonly IAmazonSQS _sqs;
        private string _queueUrl;

        public SqsQueueDispatcher(IAmazonSQS sqs, string queueUrl)
        {
            _sqs = sqs ?? throw new ArgumentNullException(nameof(sqs));
            _queueUrl = string.IsNullOrEmpty(queueUrl) ? throw new ArgumentNullException(nameof(queueUrl)) : queueUrl;
        }

        public async Task InitializeAsync()
        {
            try
            {
                await _sqs.GetQueueAttributesAsync(new GetQueueAttributesRequest
                {
                    QueueUrl = _queueUrl,
                    AttributeNames = { "QueueArn" }
                }).ConfigureAwait(false);
            }
            catch (QueueDoesNotExistException)
            {
                string queueName = ExtractQueueName(_queueUrl);
                CreateQueueResponse response = await _sqs.CreateQueueAsync(new CreateQueueRequest
                {
                    QueueName = queueName
                }).ConfigureAwait(false);
                _queueUrl = response.QueueUrl;
            }
        }

        public Task EnqueueAsync(string message)
        {
            if (string.IsNullOrEmpty(message))
            {
                throw new ArgumentNullException(nameof(message));
            }

            string body = Convert.ToBase64String(Encoding.UTF8.GetBytes(message));
            return _sqs.SendMessageAsync(new SendMessageRequest
            {
                QueueUrl = _queueUrl,
                MessageBody = body
            });
        }

        private static string ExtractQueueName(string queueUrl)
        {
            if (string.IsNullOrEmpty(queueUrl))
            {
                throw new ArgumentNullException(nameof(queueUrl));
            }

            Uri uri = new Uri(queueUrl);
            return uri.Segments.Last().Trim('/');
        }
    }
}
