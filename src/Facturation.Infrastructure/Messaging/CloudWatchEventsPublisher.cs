using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Amazon.CloudWatchEvents;
using Amazon.CloudWatchEvents.Model;

namespace Facturation.Infrastructure.Messaging
{
    /// <summary>
    /// Publication d'evenements personnalisés sur Amazon CloudWatch Events (ancien EventBridge).
    /// </summary>
    public class CloudWatchEventsPublisher : IEventPublisher
    {
        private readonly IAmazonCloudWatchEvents _eventsClient;
        private readonly string _source;
        private readonly string _defaultDetailType;

        public CloudWatchEventsPublisher(IAmazonCloudWatchEvents eventsClient, string source, string defaultDetailType = "facturation.event")
        {
            _eventsClient = eventsClient ?? throw new ArgumentNullException(nameof(eventsClient));
            _source = string.IsNullOrEmpty(source) ? throw new ArgumentNullException(nameof(source)) : source;
            _defaultDetailType = string.IsNullOrEmpty(defaultDetailType) ? "facturation.event" : defaultDetailType;
        }

        public Task PublishAsync(string subject, string payload)
        {
            if (string.IsNullOrEmpty(payload))
            {
                throw new ArgumentNullException(nameof(payload));
            }

            string detailType = string.IsNullOrEmpty(subject) ? _defaultDetailType : subject;

            var request = new PutEventsRequest
            {
                Entries = new List<PutEventsRequestEntry>
                {
                    new PutEventsRequestEntry
                    {
                        Source = _source,
                        DetailType = detailType,
                        Detail = payload,
                        Time = DateTime.UtcNow
                    }
                }
            };

            return _eventsClient.PutEventsAsync(request);
        }
    }
}
