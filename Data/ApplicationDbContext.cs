using BibliothequeWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace BibliothequeWeb.Data;

/// <summary>
/// Contexte Entity Framework Core pour la base de données
/// Configure les relations et l'héritage TPH pour Compte
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Compte> Comptes { get; set; }
    public DbSet<Utilisateur> Utilisateurs { get; set; }
    public DbSet<Admin> Admins { get; set; }
    public DbSet<Article> Articles { get; set; }
    public DbSet<Categorie> Categories { get; set; }
    public DbSet<Favori> Favoris { get; set; }
    public DbSet<Telechargement> Telechargements { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuration de l'héritage TPH pour Compte
        modelBuilder.Entity<Compte>()
            .HasDiscriminator<string>("Discriminator")
            .HasValue<Utilisateur>("Utilisateur")
            .HasValue<Admin>("Admin");

        // Configuration des relations

        // Relation Article -> Categorie (Many-to-One)
        modelBuilder.Entity<Article>() // Changé de Livre à Article
            .HasOne(a => a.Categorie)
            .WithMany(c => c.Articles) // Changé de Livres à Articles
            .HasForeignKey(a => a.CategorieId)
            .OnDelete(DeleteBehavior.SetNull);

        // Relation Favori -> Utilisateur (Many-to-One)
        modelBuilder.Entity<Favori>()
            .HasOne(f => f.Utilisateur)
            .WithMany(u => u.Favoris)
            .HasForeignKey(f => f.UtilisateurId)
            .OnDelete(DeleteBehavior.Cascade);

        // Relation Favori -> Article (Many-to-One)
        modelBuilder.Entity<Favori>()
            .HasOne(f => f.Article) // Changé de Livre à Article
            .WithMany(a => a.Favoris) // Changé de Livre à Article
            .HasForeignKey(f => f.ArticleId) // Changé de LivreId à ArticleId
            .OnDelete(DeleteBehavior.Cascade);

        // Relation Telechargement -> Utilisateur (Many-to-One)
        modelBuilder.Entity<Telechargement>()
            .HasOne(t => t.Utilisateur)
            .WithMany(u => u.Telechargements)
            .HasForeignKey(t => t.UtilisateurId)
            .OnDelete(DeleteBehavior.Cascade);

        // Relation Telechargement -> Article (Many-to-One)
        modelBuilder.Entity<Telechargement>()
            .HasOne(t => t.Article) // Changé de Livre à Article
            .WithMany(a => a.Telechargements) // Changé de Livre à Article
            .HasForeignKey(t => t.ArticleId) // Changé de LivreId à ArticleId
            .OnDelete(DeleteBehavior.Cascade);

        // Contrainte unique : un utilisateur ne peut pas avoir le même article en favori deux fois
        modelBuilder.Entity<Favori>()
            .HasIndex(f => new { f.UtilisateurId, f.ArticleId }) // Changé de LivreId à ArticleId
            .IsUnique();

        // Configuration des index pour améliorer les performances
        modelBuilder.Entity<Article>() // Changé de Livre à Article
            .HasIndex(a => a.Titre);

        modelBuilder.Entity<Compte>()
            .HasIndex(c => c.Email)
            .IsUnique();
    }
}