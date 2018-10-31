using System.Threading.Tasks;
using Facturation.Domain;

namespace Facturation.Infrastructure.Search
{
    public class NoopSearchIndexer : ISearchIndexer
    {
        public Task IndexFactureAsync(Facture facture)
        {
            return Task.CompletedTask;
        }

        public Task DeleteFactureAsync(string factureNumero)
        {
            return Task.CompletedTask;
        }
    }
}
