using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Facturation.Infrastructure.Messaging
{
    public class CompositeEventPublisher : IEventPublisher, IDisposable
    {
        private readonly IReadOnlyCollection<IEventPublisher> _publishers;

        public CompositeEventPublisher(IReadOnlyCollection<IEventPublisher> publishers)
        {
            _publishers = publishers ?? throw new ArgumentNullException(nameof(publishers));
        }

        public async Task PublishAsync(string subject, string payload)
        {
            foreach (IEventPublisher publisher in _publishers)
            {
                await publisher.PublishAsync(subject, payload).ConfigureAwait(false);
            }
        }

        public void Dispose()
        {
            foreach (IEventPublisher publisher in _publishers)
            {
                if (publisher is IDisposable disposable)
                {
                    disposable.Dispose();
                }
            }
        }
    }
}
