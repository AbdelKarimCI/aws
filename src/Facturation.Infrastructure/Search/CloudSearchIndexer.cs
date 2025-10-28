using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Amazon.CloudSearchDomain;
using Amazon.CloudSearchDomain.Model;
using Facturation.Domain;
using Newtonsoft.Json;

namespace Facturation.Infrastructure.Search
{
    /// <summary>
    /// Indexation CloudSearch (document service).
    /// </summary>
    public class CloudSearchIndexer : ISearchIndexer, IDisposable
    {
        private readonly IAmazonCloudSearchDomain _cloudSearch;

        public CloudSearchIndexer(string documentEndpoint)
        {
            if (string.IsNullOrEmpty(documentEndpoint))
            {
                throw new ArgumentNullException(nameof(documentEndpoint));
            }

            var config = new AmazonCloudSearchDomainConfig
            {
                ServiceURL = documentEndpoint
            };

            _cloudSearch = new AmazonCloudSearchDomainClient(config);
        }

        // Utilisee dans les tests/injections pour passer un client mock.
        internal CloudSearchIndexer(IAmazonCloudSearchDomain cloudSearch)
        {
            _cloudSearch = cloudSearch ?? throw new ArgumentNullException(nameof(cloudSearch));
        }

        public Task IndexFactureAsync(Facture facture)
        {
            if (facture == null)
            {
                throw new ArgumentNullException(nameof(facture));
            }

            var batch = new[]
            {
                new CloudSearchDocument
                {
                    Type = "add",
                    Id = facture.Numero,
                    Fields = BuildFields(facture)
                }
            };

            return UploadAsync(batch);
        }

        public Task DeleteFactureAsync(string factureNumero)
        {
            if (string.IsNullOrEmpty(factureNumero))
            {
                throw new ArgumentNullException(nameof(factureNumero));
            }

            var batch = new[]
            {
                new CloudSearchDocument
                {
                    Type = "delete",
                    Id = factureNumero
                }
            };

            return UploadAsync(batch);
        }

        private Task UploadAsync(IEnumerable<CloudSearchDocument> documents)
        {
            string json = JsonConvert.SerializeObject(documents);
            byte[] payload = Encoding.UTF8.GetBytes(json);

            var request = new UploadDocumentsRequest
            {
                ContentType = ContentType.ApplicationJson,
                Documents = new MemoryStream(payload)
            };

            return _cloudSearch.UploadDocumentsAsync(request);
        }

        private static Dictionary<string, object> BuildFields(Facture facture)
        {
            var fields = new Dictionary<string, object>
            {
                ["numero"] = facture.Numero,
                ["clientIdentifiant"] = facture.Client.Identifiant,
                ["clientNom"] = facture.Client.Nom,
                ["total"] = facture.TotalHT,
                ["dateEmission"] = facture.DateEmission.ToString("o")
            };

            var produits = new List<Dictionary<string, object>>();
            foreach (DetailFacture detail in facture.Details)
            {
                produits.Add(new Dictionary<string, object>
                {
                    ["reference"] = detail.Produit.Reference,
                    ["designation"] = detail.Produit.Designation,
                    ["prix"] = detail.PrixUnitaire,
                    ["quantite"] = detail.Quantite
                });
            }

            fields["produits"] = produits;
            return fields;
        }

        public void Dispose()
        {
            (_cloudSearch as IDisposable)?.Dispose();
        }

        private class CloudSearchDocument
        {
            [JsonProperty("type")]
            public string Type { get; set; }

            [JsonProperty("id")]
            public string Id { get; set; }

            [JsonProperty("fields", NullValueHandling = NullValueHandling.Ignore)]
            public Dictionary<string, object> Fields { get; set; }
        }
    }
}
