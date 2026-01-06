using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Store.Models;

namespace Store.Data
{
    /// <summary>
    /// Contexte de base de données pour l'application de gestion de magasin
    /// Hérite de IdentityDbContext pour la gestion des utilisateurs et rôles
    /// </summary>
    public class StoreDbContext : IdentityDbContext<Utilisateur>
    {
        public StoreDbContext(DbContextOptions<StoreDbContext> options)
  : base(options)
   {
    }

        // DbSets pour les entités
        public DbSet<Categorie> Categories { get; set; }
        public DbSet<Produit> Produits { get; set; }
  public DbSet<Fournisseur> Fournisseurs { get; set; }
        public DbSet<Vente> Ventes { get; set; }
        public DbSet<LigneVente> LignesVente { get; set; }
        public DbSet<Achat> Achats { get; set; }
        public DbSet<LigneAchat> LignesAchat { get; set; }
        public DbSet<Commande> Commandes { get; set; }
        public DbSet<LigneCommande> LignesCommande { get; set; }
        public DbSet<NotificationStock> NotificationsStock { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
     base.OnModelCreating(builder);

            // Configuration de la table Produit
            builder.Entity<Produit>(entity =>
 {
    entity.HasIndex(p => p.Code).IsUnique();
          entity.HasOne(p => p.Categorie)
         .WithMany(c => c.Produits)
       .HasForeignKey(p => p.CategorieId)
            .OnDelete(DeleteBehavior.SetNull);
            });

            // Configuration de la table Vente
            builder.Entity<Vente>(entity =>
      {
        entity.HasIndex(v => v.NumeroFacture).IsUnique();
      entity.HasOne(v => v.Client)
        .WithMany()
            .HasForeignKey(v => v.ClientId)
        .OnDelete(DeleteBehavior.Restrict);
      entity.HasOne(v => v.Vendeur)
      .WithMany()
            .HasForeignKey(v => v.VendeurId)
     .OnDelete(DeleteBehavior.Restrict);
    });

     // Configuration de la table LigneVente
  builder.Entity<LigneVente>(entity =>
       {
   entity.HasOne(lv => lv.Vente)
      .WithMany(v => v.LignesVente)
   .HasForeignKey(lv => lv.VenteId)
             .OnDelete(DeleteBehavior.Cascade);
   entity.HasOne(lv => lv.Produit)
    .WithMany(p => p.LignesVente)
     .HasForeignKey(lv => lv.ProduitId)
    .OnDelete(DeleteBehavior.Restrict);
     });

    // Configuration de la table Achat
 builder.Entity<Achat>(entity =>
    {
     entity.HasIndex(a => a.NumeroCommande).IsUnique();
    entity.HasOne(a => a.Fournisseur)
        .WithMany(f => f.Achats)
        .HasForeignKey(a => a.FournisseurId)
          .OnDelete(DeleteBehavior.Restrict);
            });

            // Configuration de la table LigneAchat
    builder.Entity<LigneAchat>(entity =>
   {
        entity.HasOne(la => la.Achat)
        .WithMany(a => a.LignesAchat)
            .HasForeignKey(la => la.AchatId)
     .OnDelete(DeleteBehavior.Cascade);
          entity.HasOne(la => la.Produit)
            .WithMany(p => p.LignesAchat)
    .HasForeignKey(la => la.ProduitId)
.OnDelete(DeleteBehavior.Restrict);
            });

     // Configuration de la table Commande
          builder.Entity<Commande>(entity =>
   {
     entity.HasIndex(c => c.NumeroCommande).IsUnique();
     entity.HasOne(c => c.Client)
  .WithMany(u => u.Commandes)
            .HasForeignKey(c => c.ClientId)
   .OnDelete(DeleteBehavior.Restrict);
            });

  // Configuration de la table LigneCommande
   builder.Entity<LigneCommande>(entity =>
            {
  entity.HasOne(lc => lc.Commande)
   .WithMany(c => c.LignesCommande)
   .HasForeignKey(lc => lc.CommandeId)
          .OnDelete(DeleteBehavior.Cascade);
         entity.HasOne(lc => lc.Produit)
      .WithMany()
    .HasForeignKey(lc => lc.ProduitId)
    .OnDelete(DeleteBehavior.Restrict);
       });

            // Date fixe pour le seed
    var seedDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

          // Données de seed pour les catégories
            builder.Entity<Categorie>().HasData(
                new Categorie { Id = 1, Nom = "Électronique", Description = "Produits électroniques", DateCreation = seedDate },
     new Categorie { Id = 2, Nom = "Vêtements", Description = "Articles vestimentaires", DateCreation = seedDate },
new Categorie { Id = 3, Nom = "Alimentation", Description = "Produits alimentaires", DateCreation = seedDate },
new Categorie { Id = 4, Nom = "Maison", Description = "Articles pour la maison", DateCreation = seedDate },
 new Categorie { Id = 5, Nom = "Sports", Description = "Équipements sportifs", DateCreation = seedDate }
            );
        }
    }
}
