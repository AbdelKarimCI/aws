using System.Threading.Tasks;

namespace Facturation.Infrastructure.Messaging
{
    /// <summary>
    /// Implémentation neutre lorsque Service Bus n'est pas configuré.
    /// </summary>
    public class NoopEventPublisher : IEventPublisher
    {
        public Task PublishAsync(string subject, string payload)
        {
            return Task.CompletedTask;
        }
    }
}
