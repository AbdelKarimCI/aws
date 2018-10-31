using System.Threading.Tasks;

namespace Facturation.Infrastructure
{
    public interface IAwsInitializable
    {
        Task InitializeAsync();
    }
}
