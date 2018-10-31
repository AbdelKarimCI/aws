using System.Threading.Tasks;

namespace Facturation.Infrastructure.Audit
{
    public class NullAuditWriter : IAuditWriter
    {
        public Task WriteAsync(string category, object payload)
        {
            return Task.CompletedTask;
        }
    }
}
