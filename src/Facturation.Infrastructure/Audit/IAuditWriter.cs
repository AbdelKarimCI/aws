using System.Threading.Tasks;

namespace Facturation.Infrastructure.Audit
{
    public interface IAuditWriter
    {
        Task WriteAsync(string category, object payload);
    }
}
