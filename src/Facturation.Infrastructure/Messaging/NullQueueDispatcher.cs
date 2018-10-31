using System.Threading.Tasks;

namespace Facturation.Infrastructure.Messaging
{
    public class NullQueueDispatcher : IQueueDispatcher
    {
        public Task EnqueueAsync(string message)
        {
            return Task.CompletedTask;
        }
    }
}
