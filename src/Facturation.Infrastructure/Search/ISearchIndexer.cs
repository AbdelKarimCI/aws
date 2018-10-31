using System.Threading.Tasks;
using Facturation.Domain;

namespace Facturation.Infrastructure.Search
{
    public interface ISearchIndexer
    {
        Task IndexFactureAsync(Facture facture);
        Task DeleteFactureAsync(string factureNumero);
    }
}
