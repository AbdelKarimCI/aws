using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Facturation.Data.Entities;
using Facturation.Domain;
using Microsoft.EntityFrameworkCore;

namespace Facturation.Data
{
    public class DetailFactureRepository
    {
        private readonly Func<FacturationContext> _contextFactory;
        private readonly ProduitRepository _produitRepository;

        internal DetailFactureRepository(Func<FacturationContext> contextFactory)
        {
            _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
            _produitRepository = new ProduitRepository(contextFactory);
        }

        public IList<DetailFacture> GetByFacture(string numero)
        {
            if (string.IsNullOrEmpty(numero))
            {
                throw new ArgumentNullException(nameof(numero));
            }

            using (FacturationContext context = _contextFactory())
            {
                FactureEntity entity = context.Factures
                    .AsNoTracking()
                    .Include(f => f.Details)
                    .ThenInclude(d => d.Produit)
                    .FirstOrDefault(f => f.Numero == numero);

                if (entity == null)
                {
                    return new List<DetailFacture>();
                }

                return entity.Details
                    .Select(ToDomain)
                    .ToList();
            }
        }

        public void AddDetail(string numero, DetailFacture detail)
        {
            if (string.IsNullOrEmpty(numero))
            {
                throw new ArgumentNullException(nameof(numero));
            }

            if (detail == null)
            {
                throw new ArgumentNullException(nameof(detail));
            }

            using (FacturationContext context = _contextFactory())
            {
                FactureEntity facture = context.Factures
                    .Include(f => f.Details)
                    .ThenInclude(d => d.Produit)
                    .FirstOrDefault(f => f.Numero == numero);
                if (facture == null)
                {
                    throw new InvalidOperationException("Facture introuvable: " + numero);
                }

                ProduitEntity produit = _produitRepository.EnsureProduit(context, detail.Produit);
                var entity = new DetailEntity
                {
                    Produit = produit,
                    ProduitReference = detail.Produit.Reference,
                    Designation = detail.Produit.Designation,
                    PrixUnitaire = detail.PrixUnitaire,
                    Quantite = detail.Quantite,
                    TotalLigne = detail.TotalLigne
                };

                facture.Details.Add(entity);
                facture.TotalHT = facture.Details.Sum(d => d.TotalLigne);
                context.SaveChanges();
            }
        }

        public void UpdateDetail(string numero, DetailFacture detail)
        {
            if (string.IsNullOrEmpty(numero))
            {
                throw new ArgumentNullException(nameof(numero));
            }

            if (detail == null)
            {
                throw new ArgumentNullException(nameof(detail));
            }

            using (FacturationContext context = _contextFactory())
            {
                FactureEntity facture = context.Factures
                    .Include(f => f.Details)
                    .ThenInclude(d => d.Produit)
                    .FirstOrDefault(f => f.Numero == numero);
                if (facture == null)
                {
                    throw new InvalidOperationException("Facture introuvable: " + numero);
                }

                DetailEntity entity = facture.Details.FirstOrDefault(d => d.ProduitReference == detail.Produit.Reference);
                if (entity == null)
                {
                    throw new InvalidOperationException("Detail introuvable pour le produit: " + detail.Produit.Reference);
                }

                ProduitEntity produit = _produitRepository.EnsureProduit(context, detail.Produit);
                entity.Produit = produit;
                entity.ProduitReference = detail.Produit.Reference;
                entity.Designation = detail.Produit.Designation;
                entity.PrixUnitaire = detail.PrixUnitaire;
                entity.Quantite = detail.Quantite;
                entity.TotalLigne = detail.TotalLigne;

                facture.TotalHT = facture.Details.Sum(d => d.TotalLigne);
                context.SaveChanges();
            }
        }

        public void DeleteDetail(string numero, string produitReference)
        {
            if (string.IsNullOrEmpty(numero))
            {
                throw new ArgumentNullException(nameof(numero));
            }

            if (string.IsNullOrEmpty(produitReference))
            {
                throw new ArgumentNullException(nameof(produitReference));
            }

            using (FacturationContext context = _contextFactory())
            {
                FactureEntity facture = context.Factures
                    .Include(f => f.Details)
                    .FirstOrDefault(f => f.Numero == numero);
                if (facture == null)
                {
                    return;
                }

                DetailEntity entity = facture.Details.FirstOrDefault(d => d.ProduitReference == produitReference);
                if (entity == null)
                {
                    return;
                }

                facture.Details.Remove(entity);
                context.Details.Remove(entity);

                facture.TotalHT = facture.Details.Sum(d => d.TotalLigne);
                context.SaveChanges();
            }
        }

        private static DetailFacture ToDomain(DetailEntity entity)
        {
            Produit produit = new Produit(entity.ProduitReference, entity.Designation, entity.PrixUnitaire);
            return new DetailFacture(produit, entity.Quantite, entity.PrixUnitaire);
        }

        public Task<IList<DetailFacture>> GetByFactureAsync(string numero)
        {
            return Task.Run<IList<DetailFacture>>(() => GetByFacture(numero));
        }

        public Task AddDetailAsync(string numero, DetailFacture detail)
        {
            return Task.Run(() => AddDetail(numero, detail));
        }

        public Task UpdateDetailAsync(string numero, DetailFacture detail)
        {
            return Task.Run(() => UpdateDetail(numero, detail));
        }

        public Task DeleteDetailAsync(string numero, string produitReference)
        {
            return Task.Run(() => DeleteDetail(numero, produitReference));
        }
    }
}
