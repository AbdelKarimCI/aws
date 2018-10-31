using System;
using System.Threading.Tasks;
using Amazon.SimpleNotificationService;
using Amazon.SimpleNotificationService.Model;

namespace Facturation.Infrastructure.Messaging
{
    /// <summary>
    /// Publication d'evenements via Amazon SNS.
    /// </summary>
    public class SnsTopicPublisher : IEventPublisher
    {
        private readonly IAmazonSimpleNotificationService _sns;
        private readonly string _topicArn;

        public SnsTopicPublisher(IAmazonSimpleNotificationService sns, string topicArn)
        {
            _sns = sns ?? throw new ArgumentNullException(nameof(sns));
            _topicArn = string.IsNullOrEmpty(topicArn) ? throw new ArgumentNullException(nameof(topicArn)) : topicArn;
        }

        public Task PublishAsync(string subject, string payload)
        {
            if (string.IsNullOrEmpty(payload))
            {
                throw new ArgumentNullException(nameof(payload));
            }

            var request = new PublishRequest
            {
                TopicArn = _topicArn,
                Message = payload,
                Subject = string.IsNullOrEmpty(subject) ? "facturation" : subject
            };

            return _sns.PublishAsync(request);
        }
    }
}
