using System;
using System.IO;
using System.Threading.Tasks;

namespace Facturation.Infrastructure.Storage
{
    public class NullAttachmentStorage : IAttachmentStorage
    {
        public Task<Stream> DownloadAsync(string factureNumero, string fileName)
        {
            throw new NotSupportedException("Amazon S3 non configure.");
        }

        public Task<string> UploadAsync(string factureNumero, string fileName, Stream content)
        {
            throw new NotSupportedException("Amazon S3 non configure.");
        }
    }
}
