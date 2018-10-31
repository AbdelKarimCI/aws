using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Facturation.Data.Entities;
using Facturation.Domain;
using Microsoft.EntityFrameworkCore;

namespace Facturation.Data
{
    public class ClientRepository
    {
        private readonly Func<FacturationContext> _contextFactory;

        internal ClientRepository(Func<FacturationContext> contextFactory)
        {
            _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
        }

        public IList<Client> GetAll()
        {
            using (FacturationContext context = _contextFactory())
            {
                return context.Clients
                    .AsNoTracking()
                    .OrderBy(c => c.Nom)
                    .ToList()
                    .Select(ToDomain)
                    .ToList();
            }
        }

        public Client GetByIdentifiant(string identifiant)
        {
            if (string.IsNullOrEmpty(identifiant))
            {
                throw new ArgumentNullException(nameof(identifiant));
            }

            using (FacturationContext context = _contextFactory())
            {
                ClientEntity entity = context.Clients
                    .AsNoTracking()
                    .FirstOrDefault(c => c.Identifiant == identifiant);
                return entity == null ? null : ToDomain(entity);
            }
        }

        public void Create(Client client)
        {
            if (client == null)
            {
                throw new ArgumentNullException(nameof(client));
            }

            using (FacturationContext context = _contextFactory())
            {
                var entity = new ClientEntity
                {
                    Identifiant = client.Identifiant,
                    Nom = client.Nom,
                    Email = client.Email
                };

                context.Clients.Add(entity);
                context.SaveChanges();
            }
        }

        public void Update(Client client)
        {
            if (client == null)
            {
                throw new ArgumentNullException(nameof(client));
            }

            using (FacturationContext context = _contextFactory())
            {
                ClientEntity entity = context.Clients.FirstOrDefault(c => c.Identifiant == client.Identifiant);
                if (entity == null)
                {
                    throw new InvalidOperationException("Client introuvable: " + client.Identifiant);
                }

                entity.Nom = client.Nom;
                entity.Email = client.Email;
                context.Entry(entity).State = EntityState.Modified;
                context.SaveChanges();
            }
        }

        public void Delete(string identifiant)
        {
            if (string.IsNullOrEmpty(identifiant))
            {
                throw new ArgumentNullException(nameof(identifiant));
            }

            using (FacturationContext context = _contextFactory())
            {
                ClientEntity entity = context.Clients.FirstOrDefault(c => c.Identifiant == identifiant);
                if (entity == null)
                {
                    return;
                }

                context.Clients.Remove(entity);
                context.SaveChanges();
            }
        }

        internal ClientEntity EnsureClient(FacturationContext context, Client client)
        {
            ClientEntity entity = context.Clients.FirstOrDefault(c => c.Identifiant == client.Identifiant);
            if (entity == null)
            {
                entity = new ClientEntity
                {
                    Identifiant = client.Identifiant,
                    Nom = client.Nom,
                    Email = client.Email
                };
                context.Clients.Add(entity);
            }
            else
            {
                entity.Nom = client.Nom;
                entity.Email = client.Email;
            }

            return entity;
        }

        private static Client ToDomain(ClientEntity entity)
        {
            return new Client(entity.Identifiant, entity.Nom, entity.Email);
        }

        public Task<IList<Client>> GetAllAsync()
        {
            return Task.Run(() => GetAll());
        }

        public Task<Client> GetByIdentifiantAsync(string identifiant)
        {
            return Task.Run(() => GetByIdentifiant(identifiant));
        }

        public Task CreateAsync(Client client)
        {
            return Task.Run(() => Create(client));
        }

        public Task UpdateAsync(Client client)
        {
            return Task.Run(() => Update(client));
        }

        public Task DeleteAsync(string identifiant)
        {
            return Task.Run(() => Delete(identifiant));
        }
    }
}
