using BibliothequeWeb.Models;

namespace BibliothequeWeb.Services;

/// <summary>
/// Interface du service pour la gestion des livres
/// </summary>
// Renommer le fichier et l'interface
public interface IArticleService
{
    Task<Article?> GetByIdAsync(int id);
    Task<IEnumerable<Article>> GetAllAsync();
    Task<IEnumerable<Article>> SearchAsync(string searchTerm);
    Task<IEnumerable<Article>> GetByCategorieIdAsync(int categorieId);
    Task<Article> CreateAsync(Article article);
    Task UpdateAsync(Article article);
    Task DeleteAsync(int id);
}

