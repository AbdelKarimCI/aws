using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Facturation.Data.Entities;
using Facturation.Domain;
using Microsoft.EntityFrameworkCore;

namespace Facturation.Data
{
    public class ProduitRepository
    {
        private readonly Func<FacturationContext> _contextFactory;

        internal ProduitRepository(Func<FacturationContext> contextFactory)
        {
            _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
        }

        public IList<Produit> GetAll()
        {
            using (FacturationContext context = _contextFactory())
            {
                return context.Produits
                    .AsNoTracking()
                    .OrderBy(p => p.Designation)
                    .ToList()
                    .Select(ToDomain)
                    .ToList();
            }
        }

        public Produit GetByReference(string reference)
        {
            if (string.IsNullOrEmpty(reference))
            {
                throw new ArgumentNullException(nameof(reference));
            }

            using (FacturationContext context = _contextFactory())
            {
                ProduitEntity entity = context.Produits
                    .AsNoTracking()
                    .FirstOrDefault(p => p.Reference == reference);
                return entity == null ? null : ToDomain(entity);
            }
        }

        public void Create(Produit produit)
        {
            if (produit == null)
            {
                throw new ArgumentNullException(nameof(produit));
            }

            using (FacturationContext context = _contextFactory())
            {
                var entity = new ProduitEntity
                {
                    Reference = produit.Reference,
                    Designation = produit.Designation,
                    PrixUnitaire = produit.PrixUnitaire
                };

                context.Produits.Add(entity);
                context.SaveChanges();
            }
        }

        public void Update(Produit produit)
        {
            if (produit == null)
            {
                throw new ArgumentNullException(nameof(produit));
            }

            using (FacturationContext context = _contextFactory())
            {
                ProduitEntity entity = context.Produits.FirstOrDefault(p => p.Reference == produit.Reference);
                if (entity == null)
                {
                    throw new InvalidOperationException("Produit introuvable: " + produit.Reference);
                }

                entity.Designation = produit.Designation;
                entity.PrixUnitaire = produit.PrixUnitaire;
                context.Entry(entity).State = EntityState.Modified;
                context.SaveChanges();
            }
        }

        public void Delete(string reference)
        {
            if (string.IsNullOrEmpty(reference))
            {
                throw new ArgumentNullException(nameof(reference));
            }

            using (FacturationContext context = _contextFactory())
            {
                ProduitEntity entity = context.Produits.FirstOrDefault(p => p.Reference == reference);
                if (entity == null)
                {
                    return;
                }

                context.Produits.Remove(entity);
                context.SaveChanges();
            }
        }

        internal ProduitEntity EnsureProduit(FacturationContext context, Produit produit)
        {
            ProduitEntity entity = context.Produits.FirstOrDefault(p => p.Reference == produit.Reference);
            if (entity == null)
            {
                entity = new ProduitEntity
                {
                    Reference = produit.Reference,
                    Designation = produit.Designation,
                    PrixUnitaire = produit.PrixUnitaire
                };
                context.Produits.Add(entity);
            }
            else
            {
                entity.Designation = produit.Designation;
                entity.PrixUnitaire = produit.PrixUnitaire;
            }

            return entity;
        }

        private static Produit ToDomain(ProduitEntity entity)
        {
            return new Produit(entity.Reference, entity.Designation, entity.PrixUnitaire);
        }

        public Task<IList<Produit>> GetAllAsync()
        {
            return Task.Run(() => GetAll());
        }

        public Task<Produit> GetByReferenceAsync(string reference)
        {
            return Task.Run(() => GetByReference(reference));
        }

        public Task CreateAsync(Produit produit)
        {
            return Task.Run(() => Create(produit));
        }

        public Task UpdateAsync(Produit produit)
        {
            return Task.Run(() => Update(produit));
        }

        public Task DeleteAsync(string reference)
        {
            return Task.Run(() => Delete(reference));
        }
    }
}
