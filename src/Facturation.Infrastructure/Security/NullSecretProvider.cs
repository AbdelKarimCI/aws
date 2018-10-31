using System.Threading.Tasks;

namespace Facturation.Infrastructure.Security
{
    public class NullSecretProvider : ISecretProvider
    {
        public Task<string> GetSecretAsync(string secretName)
        {
            return Task.FromResult<string>(null);
        }
    }
}
