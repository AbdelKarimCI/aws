using System;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Util;

namespace Facturation.Infrastructure.Storage
{
    /// <summary>
    /// Stockage des pieces jointes dans Amazon S3.
    /// </summary>
    public class S3AttachmentStorage : IAttachmentStorage, IAwsInitializable
    {
        private readonly IAmazonS3 _s3;
        private readonly string _bucketName;
        private readonly string _prefix;

        public S3AttachmentStorage(IAmazonS3 s3, string bucketName, string prefix = null)
        {
            _s3 = s3 ?? throw new ArgumentNullException(nameof(s3));
            _bucketName = string.IsNullOrEmpty(bucketName) ? throw new ArgumentNullException(nameof(bucketName)) : bucketName;
            _prefix = string.IsNullOrEmpty(prefix) ? null : prefix.Trim().Trim('/');
        }

        public async Task InitializeAsync()
        {
            bool exists = await AmazonS3Util.DoesS3BucketExistV2Async(_s3, _bucketName).ConfigureAwait(false);
            if (!exists)
            {
                await _s3.PutBucketAsync(new PutBucketRequest
                {
                    BucketName = _bucketName
                }).ConfigureAwait(false);
            }
        }

        public async Task<string> UploadAsync(string factureNumero, string fileName, Stream content)
        {
            if (string.IsNullOrEmpty(factureNumero))
            {
                throw new ArgumentNullException(nameof(factureNumero));
            }

            if (string.IsNullOrEmpty(fileName))
            {
                throw new ArgumentNullException(nameof(fileName));
            }

            if (content == null)
            {
                throw new ArgumentNullException(nameof(content));
            }

            string key = BuildObjectKey(factureNumero, fileName);
            var request = new PutObjectRequest
            {
                BucketName = _bucketName,
                Key = key,
                InputStream = content
            };
            await _s3.PutObjectAsync(request).ConfigureAwait(false);
            return string.Format(CultureInfo.InvariantCulture, "s3://{0}/{1}", _bucketName, key);
        }

        public async Task<Stream> DownloadAsync(string factureNumero, string fileName)
        {
            if (string.IsNullOrEmpty(factureNumero))
            {
                throw new ArgumentNullException(nameof(factureNumero));
            }

            if (string.IsNullOrEmpty(fileName))
            {
                throw new ArgumentNullException(nameof(fileName));
            }

            string key = BuildObjectKey(factureNumero, fileName);
            var response = await _s3.GetObjectAsync(new GetObjectRequest
            {
                BucketName = _bucketName,
                Key = key
            }).ConfigureAwait(false);

            MemoryStream stream = new MemoryStream();
            await response.ResponseStream.CopyToAsync(stream).ConfigureAwait(false);
            stream.Position = 0;
            return stream;
        }

        private string BuildObjectKey(string factureNumero, string fileName)
        {
            string baseKey = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", factureNumero.ToLowerInvariant(), fileName);
            return string.IsNullOrEmpty(_prefix) ? baseKey : string.Format(CultureInfo.InvariantCulture, "{0}/{1}", _prefix, baseKey);
        }
    }
}
