using System.Threading.Tasks;

namespace Facturation.Infrastructure.Messaging
{
    /// <summary>
    /// File d'attente legere (Amazon SQS) pour orchestrer les traitements differes.
    /// </summary>
    public interface IQueueDispatcher
    {
        Task EnqueueAsync(string message);
    }
}
