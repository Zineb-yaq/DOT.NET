using BibliothequeWeb.Models;

namespace BibliothequeWeb.Repositories;

/// <summary>
/// Interface du repository pour la gestion des favoris
/// </summary>
public interface IFavoriRepository
{
    Task<IEnumerable<Favori>> GetByUserIdAsync(int utilisateurId);
    Task<Favori?> GetByUserAndArticleAsync(int utilisateurId, int articleId); // Changé de Livre à Article
    Task<Favori> AddAsync(Favori favori);
    Task UpdateAsync(Favori favori);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int utilisateurId, int articleId); // Changé de Livre à Article
}