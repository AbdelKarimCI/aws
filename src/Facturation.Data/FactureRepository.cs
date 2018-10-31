using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Facturation.Data.Entities;
using Facturation.Domain;
using Microsoft.EntityFrameworkCore;

namespace Facturation.Data
{
    public class FactureRepository
    {
        private readonly Func<FacturationContext> _contextFactory;
        private readonly ClientRepository _clientRepository;
        private readonly ProduitRepository _produitRepository;

        internal FactureRepository(Func<FacturationContext> contextFactory)
        {
            _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
            _clientRepository = new ClientRepository(contextFactory);
            _produitRepository = new ProduitRepository(contextFactory);
        }

        public IList<Facture> GetAll()
        {
            using (FacturationContext context = _contextFactory())
            {
                IList<FactureEntity> entities = context.Factures
                    .AsNoTracking()
                    .Include(f => f.Client)
                    .Include(f => f.Details)
                    .ThenInclude(d => d.Produit)
                    .ToList();

                return entities
                    .Select(ToDomain)
                    .ToList();
            }
        }

        public Facture GetByNumero(string numero)
        {
            if (string.IsNullOrEmpty(numero))
            {
                throw new ArgumentNullException(nameof(numero));
            }

            using (FacturationContext context = _contextFactory())
            {
                FactureEntity entity = context.Factures
                    .AsNoTracking()
                    .Include(f => f.Client)
                    .Include(f => f.Details)
                    .ThenInclude(d => d.Produit)
                    .FirstOrDefault(f => f.Numero == numero);

                return entity == null ? null : ToDomain(entity);
            }
        }

        public void Create(Facture facture)
        {
            if (facture == null)
            {
                throw new ArgumentNullException(nameof(facture));
            }

            using (FacturationContext context = _contextFactory())
            {
                ClientEntity clientEntity = _clientRepository.EnsureClient(context, facture.Client);

                var factureEntity = new FactureEntity
                {
                    Numero = facture.Numero,
                    DateEmission = facture.DateEmission,
                    Client = clientEntity
                };

                foreach (DetailFacture detail in facture.Details)
                {
                    ProduitEntity produitEntity = _produitRepository.EnsureProduit(context, detail.Produit);

                    var detailEntity = new DetailEntity
                    {
                        Produit = produitEntity,
                        ProduitReference = detail.Produit.Reference,
                        Designation = detail.Produit.Designation,
                        PrixUnitaire = detail.PrixUnitaire,
                        Quantite = detail.Quantite,
                        TotalLigne = detail.TotalLigne
                    };

                    factureEntity.Details.Add(detailEntity);
                }

                factureEntity.TotalHT = factureEntity.Details.Sum(d => d.TotalLigne);

                context.Factures.Add(factureEntity);
                context.SaveChanges();
            }
        }

        public void Update(Facture facture)
        {
            if (facture == null)
            {
                throw new ArgumentNullException(nameof(facture));
            }

            using (FacturationContext context = _contextFactory())
            {
                FactureEntity entity = context.Factures
                    .Include(f => f.Details)
                    .ThenInclude(d => d.Produit)
                    .FirstOrDefault(f => f.Numero == facture.Numero);

                if (entity == null)
                {
                    throw new InvalidOperationException("Facture introuvable: " + facture.Numero);
                }

                entity.DateEmission = facture.DateEmission;
                ClientEntity clientEntity = _clientRepository.EnsureClient(context, facture.Client);
                entity.Client = clientEntity;

                foreach (DetailEntity detail in entity.Details.ToList())
                {
                    context.Details.Remove(detail);
                }

                entity.Details.Clear();

                foreach (DetailFacture detail in facture.Details)
                {
                    ProduitEntity produitEntity = _produitRepository.EnsureProduit(context, detail.Produit);
                    var detailEntity = new DetailEntity
                    {
                        Produit = produitEntity,
                        ProduitReference = detail.Produit.Reference,
                        Designation = detail.Produit.Designation,
                        PrixUnitaire = detail.PrixUnitaire,
                        Quantite = detail.Quantite,
                        TotalLigne = detail.TotalLigne
                    };

                    entity.Details.Add(detailEntity);
                }

                entity.TotalHT = entity.Details.Sum(d => d.TotalLigne);

                context.Entry(entity).State = EntityState.Modified;
                context.SaveChanges();
            }
        }

        public void Delete(string numero)
        {
            if (string.IsNullOrEmpty(numero))
            {
                throw new ArgumentNullException(nameof(numero));
            }

            using (FacturationContext context = _contextFactory())
            {
                FactureEntity entity = context.Factures
                    .Include(f => f.Details)
                    .FirstOrDefault(f => f.Numero == numero);

                if (entity == null)
                {
                    return;
                }

                foreach (DetailEntity detail in entity.Details.ToList())
                {
                    context.Details.Remove(detail);
                }

                context.Factures.Remove(entity);
                context.SaveChanges();
            }
        }

        private static Facture ToDomain(FactureEntity entity)
        {
            Client client = new Client(entity.Client.Identifiant, entity.Client.Nom, entity.Client.Email);
            var facture = new Facture(entity.Numero, entity.DateEmission, client);
            foreach (DetailEntity detail in entity.Details)
            {
                Produit produit = new Produit(detail.ProduitReference, detail.Designation, detail.PrixUnitaire);
                var df = new DetailFacture(produit, detail.Quantite, detail.PrixUnitaire);
                facture.AjouterDetail(df);
            }

            return facture;
        }

        public Task<IList<Facture>> GetAllAsync()
        {
            return Task.Run(() => GetAll());
        }

        public Task<Facture> GetByNumeroAsync(string numero)
        {
            return Task.Run(() => GetByNumero(numero));
        }

        public Task CreateAsync(Facture facture)
        {
            return Task.Run(() => Create(facture));
        }

        public Task UpdateAsync(Facture facture)
        {
            return Task.Run(() => Update(facture));
        }

        public Task DeleteAsync(string numero)
        {
            return Task.Run(() => Delete(numero));
        }
    }
}
