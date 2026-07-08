using GestionCommerciale.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestionCommerciale.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {

    }

    public DbSet<Client> Clients { get; set; }

    public DbSet<Produit> Produits { get; set; }

    public DbSet<Commande> Commandes { get; set; }

    public DbSet<LigneCommande> LigneCommandes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Relation Client -> Commandes
        modelBuilder.Entity<Commande>()
            .HasOne(c => c.Client)
            .WithMany(c => c.Commandes)
            .HasForeignKey(c => c.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relation Commande -> LigneCommandes
        modelBuilder.Entity<LigneCommande>()
            .HasOne(l => l.Commande)
            .WithMany(c => c.LigneCommandes)
            .HasForeignKey(l => l.CommandeId)
            .OnDelete(DeleteBehavior.Cascade);

        // Relation Produit -> LigneCommandes
        modelBuilder.Entity<LigneCommande>()
            .HasOne(l => l.Produit)
            .WithMany(p => p.LigneCommandes)
            .HasForeignKey(l => l.ProduitId)
            .OnDelete(DeleteBehavior.Restrict);

        // Prix avec 2 décimales
        modelBuilder.Entity<Produit>()
            .Property(p => p.PrixHT)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<Commande>()
            .Property(c => c.TotalHT)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<Commande>()
            .Property(c => c.TotalTTC)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<LigneCommande>()
            .Property(l => l.PrixUnitaire)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<LigneCommande>()
            .Property(l => l.TotalLigne)
            .HasColumnType("decimal(18,2)");
    }
}