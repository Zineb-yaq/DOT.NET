using BibliothequeWeb.Models;

namespace BibliothequeWeb.Repositories;

/// <summary>
/// Interface du repository pour la gestion des articles
/// </summary>
public interface IArticleRepository
{
    Task<Article?> GetByIdAsync(int id);
    Task<IEnumerable<Article>> GetAllAsync();
    Task<IEnumerable<Article>> GetByCategorieIdAsync(int categorieId);
    Task<IEnumerable<Article>> SearchAsync(string searchTerm);
    Task<Article> AddAsync(Article article);
    Task UpdateAsync(Article article);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}
