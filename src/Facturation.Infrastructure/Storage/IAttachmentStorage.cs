using System.IO;
using System.Threading.Tasks;

namespace Facturation.Infrastructure.Storage
{
    /// <summary>
    /// Définit un service de stockage pour les pièces jointes de factures.
    /// </summary>
    public interface IAttachmentStorage
    {
        Task<string> UploadAsync(string factureNumero, string fileName, Stream content);
        Task<Stream> DownloadAsync(string factureNumero, string fileName);
    }
}
