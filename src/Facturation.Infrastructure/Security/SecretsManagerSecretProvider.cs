using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;

namespace Facturation.Infrastructure.Security
{
    public class SecretsManagerSecretProvider : ISecretProvider
    {
        private readonly IAmazonSecretsManager _secretsManager;
        private readonly string _secretPrefix;

        public SecretsManagerSecretProvider(IAmazonSecretsManager secretsManager, string secretPrefix)
        {
            _secretsManager = secretsManager ?? throw new ArgumentNullException(nameof(secretsManager));
            _secretPrefix = secretPrefix?.TrimEnd('/') ?? string.Empty;
        }

        public async Task<string> GetSecretAsync(string secretName)
        {
            if (string.IsNullOrEmpty(secretName))
            {
                throw new ArgumentNullException(nameof(secretName));
            }

            string secretId = string.IsNullOrEmpty(_secretPrefix) ? secretName : $"{_secretPrefix}/{secretName}";
            GetSecretValueResponse response = await _secretsManager.GetSecretValueAsync(new GetSecretValueRequest
            {
                SecretId = secretId
            }).ConfigureAwait(false);

            if (!string.IsNullOrEmpty(response.SecretString))
            {
                return response.SecretString;
            }

            if (response.SecretBinary != null)
            {
                return Encoding.UTF8.GetString(response.SecretBinary.ToArray());
            }

            return null;
        }
    }
}
