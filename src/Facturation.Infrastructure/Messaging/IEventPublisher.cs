using System.Threading.Tasks;

namespace Facturation.Infrastructure.Messaging
{
    /// <summary>
    /// Publication d'evenements metier vers les bus AWS (SNS, CloudWatch Events...).
    /// </summary>
    public interface IEventPublisher
    {
        Task PublishAsync(string subject, string payload);
    }
}
