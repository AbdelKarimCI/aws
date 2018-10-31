using Facturation.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Facturation.Data
{
    public class FacturationContext : DbContext
    {
        public FacturationContext(DbContextOptions<FacturationContext> options)
            : base(options)
        {
        }

        public DbSet<ClientEntity> Clients { get; set; }
        public DbSet<ProduitEntity> Produits { get; set; }
        public DbSet<FactureEntity> Factures { get; set; }
        public DbSet<DetailEntity> Details { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            ConfigureClients(modelBuilder);
            ConfigureProduits(modelBuilder);
            ConfigureFactures(modelBuilder);
            ConfigureDetails(modelBuilder);
        }

        private static void ConfigureClients(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ClientEntity>(entity =>
            {
                entity.ToTable("Clients");

                entity.HasKey(e => e.ClientId);

                entity.Property(e => e.Identifiant)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Nom)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Email)
                    .HasMaxLength(100);
            });
        }

        private static void ConfigureProduits(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProduitEntity>(entity =>
            {
                entity.ToTable("Produits");

                entity.HasKey(e => e.ProduitId);

                entity.Property(e => e.Reference)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Designation)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.PrixUnitaire)
                    .HasColumnType("decimal(18,2)");
            });
        }

        private static void ConfigureFactures(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<FactureEntity>(entity =>
            {
                entity.ToTable("Factures");

                entity.HasKey(e => e.FactureId);

                entity.Property(e => e.Numero)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.TotalHT)
                    .HasColumnType("decimal(18,2)");

                entity.HasOne(e => e.Client)
                    .WithMany(c => c.Factures)
                    .HasForeignKey(e => e.ClientId)
                    .IsRequired();
            });
        }

        private static void ConfigureDetails(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DetailEntity>(entity =>
            {
                entity.ToTable("Details");

                entity.HasKey(e => e.DetailId);

                entity.Property(e => e.ProduitReference)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Designation)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.PrixUnitaire)
                    .HasColumnType("decimal(18,2)");

                entity.Property(e => e.TotalLigne)
                    .HasColumnType("decimal(18,2)");

                entity.HasOne(e => e.Facture)
                    .WithMany(f => f.Details)
                    .HasForeignKey(e => e.FactureId)
                    .IsRequired();

                entity.HasOne(e => e.Produit)
                    .WithMany(p => p.Details)
                    .HasForeignKey(e => e.ProduitId)
                    .IsRequired();
            });
        }
    }
}
