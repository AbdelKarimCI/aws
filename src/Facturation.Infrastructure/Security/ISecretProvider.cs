using System.Threading.Tasks;

namespace Facturation.Infrastructure.Security
{
    public interface ISecretProvider
    {
        Task<string> GetSecretAsync(string secretName);
    }
}
