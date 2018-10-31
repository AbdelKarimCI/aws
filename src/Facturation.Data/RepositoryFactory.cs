using System;
using Microsoft.EntityFrameworkCore;

namespace Facturation.Data
{
    public static class RepositoryFactory
    {
        private static Func<FacturationContext> _contextFactory;

        public static void Configure(string sqlServerConnectionString)
        {
            if (string.IsNullOrEmpty(sqlServerConnectionString))
            {
                throw new ArgumentNullException(nameof(sqlServerConnectionString));
            }

            _contextFactory = () =>
            {
                var builder = new DbContextOptionsBuilder<FacturationContext>();
                builder.UseSqlServer(sqlServerConnectionString);
                return new FacturationContext(builder.Options);
            };
        }

        public static void ConfigureInMemory(string databaseName = "Facturation")
        {
            if (string.IsNullOrEmpty(databaseName))
            {
                throw new ArgumentNullException(nameof(databaseName));
            }

            _contextFactory = () =>
            {
                var builder = new DbContextOptionsBuilder<FacturationContext>();
                builder.UseInMemoryDatabase(databaseName);
                return new FacturationContext(builder.Options);
            };
        }

        public static void Configure(Func<FacturationContext> contextFactory)
        {
            _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
        }

        public static ClientRepository CreateClientRepository()
        {
            return new ClientRepository(EnsureFactory());
        }

        public static ProduitRepository CreateProduitRepository()
        {
            return new ProduitRepository(EnsureFactory());
        }

        public static FactureRepository CreateFactureRepository()
        {
            return new FactureRepository(EnsureFactory());
        }

        public static DetailFactureRepository CreateDetailRepository()
        {
            return new DetailFactureRepository(EnsureFactory());
        }

        private static Func<FacturationContext> EnsureFactory()
        {
            if (_contextFactory == null)
            {
                throw new InvalidOperationException("Configurer le RepositoryFactory avec une chaine de connexion valide avant utilisation.");
            }

            return _contextFactory;
        }
    }
}
