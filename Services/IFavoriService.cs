using BibliothequeWeb.Models;

namespace BibliothequeWeb.Services;

/// <summary>
/// Interface du service pour la gestion des favoris
/// </summary>
public interface IFavoriService
{
    Task<IEnumerable<Favori>> GetByUserIdAsync(int utilisateurId);
    Task<Favori?> GetByUserAndArticleAsync(int utilisateurId, int articleId); // Changé de Livre à Article
    Task<Favori> AddAsync(int utilisateurId, int articleId); // Changé de Livre à Article
    Task RemoveAsync(int favoriId);
    Task<bool> IsFavoriAsync(int utilisateurId, int articleId); // Changé de Livre à Article
}