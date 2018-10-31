using System;
using System.Collections.Generic;
using System.Linq;
using Facturation.Domain;

namespace Facturation.Api.Models
{
    internal static class DtoMapper
    {
        internal static ClientDto ToDto(Client client)
        {
            if (client == null)
            {
                throw new ArgumentNullException(nameof(client));
            }

            return new ClientDto
            {
                Identifiant = client.Identifiant,
                Nom = client.Nom,
                Email = client.Email
            };
        }

        internal static Client ToDomain(ClientDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            return new Client(dto.Identifiant, dto.Nom, dto.Email);
        }

        internal static ProduitDto ToDto(Produit produit)
        {
            if (produit == null)
            {
                throw new ArgumentNullException(nameof(produit));
            }

            return new ProduitDto
            {
                Reference = produit.Reference,
                Designation = produit.Designation,
                PrixUnitaire = produit.PrixUnitaire
            };
        }

        internal static Produit ToDomain(ProduitDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            return new Produit(dto.Reference, dto.Designation, dto.PrixUnitaire);
        }

        internal static DetailFactureDto ToDto(DetailFacture detail)
        {
            if (detail == null)
            {
                throw new ArgumentNullException(nameof(detail));
            }

            return new DetailFactureDto
            {
                Produit = ToDto(detail.Produit),
                Quantite = detail.Quantite,
                PrixUnitaire = detail.PrixUnitaire,
                TotalLigne = detail.TotalLigne
            };
        }

        internal static DetailFacture ToDomain(DetailFactureDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            if (dto.Produit == null)
            {
                throw new ArgumentNullException(nameof(dto.Produit));
            }

            Produit produit = ToDomain(dto.Produit);
            return new DetailFacture(produit, dto.Quantite, dto.PrixUnitaire);
        }

        internal static FactureDto ToDto(Facture facture)
        {
            if (facture == null)
            {
                throw new ArgumentNullException(nameof(facture));
            }

            IList<DetailFactureDto> details = facture.Details.Select(ToDto).ToList();

            return new FactureDto
            {
                Numero = facture.Numero,
                DateEmission = facture.DateEmission,
                Client = ToDto(facture.Client),
                Details = details,
                TotalHT = facture.TotalHT
            };
        }

        internal static Facture ToDomain(FactureDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            if (dto.Client == null)
            {
                throw new ArgumentNullException(nameof(dto.Client));
            }

            Client client = ToDomain(dto.Client);
            Facture facture = new Facture(dto.Numero, dto.DateEmission, client);

            if (dto.Details != null)
            {
                foreach (DetailFactureDto detailDto in dto.Details)
                {
                    facture.AjouterDetail(ToDomain(detailDto));
                }
            }

            return facture;
        }
    }
}
