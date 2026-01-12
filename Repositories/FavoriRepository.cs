using Microsoft.EntityFrameworkCore;
using BibliothequeWeb.Models;
using BibliothequeWeb.Data;

namespace BibliothequeWeb.Repositories;

/// <summary>
/// Repository pour la gestion des favoris
/// </summary>
public class FavoriRepository : IFavoriRepository
{
    private readonly ApplicationDbContext _context;

    public FavoriRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Favori>> GetByUserIdAsync(int utilisateurId)
    {
        return await _context.Favoris
            .Include(f => f.Article) // Changé de Livre à Article
            .ThenInclude(a => a.Categorie)
            .Where(f => f.UtilisateurId == utilisateurId)
            .OrderByDescending(f => f.DateAjout)
            .ToListAsync();
    }

    public async Task<Favori?> GetByUserAndArticleAsync(int utilisateurId, int articleId)
    {
        return await _context.Favoris
            .FirstOrDefaultAsync(f => f.UtilisateurId == utilisateurId && f.ArticleId == articleId); // Changé de LivreId à ArticleId
    }

    public async Task<Favori> AddAsync(Favori favori)
    {
        _context.Favoris.Add(favori);
        await _context.SaveChangesAsync();
        return favori;
    }

    public async Task UpdateAsync(Favori favori)
    {
        _context.Favoris.Update(favori);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var favori = await _context.Favoris.FindAsync(id);
        if (favori != null)
        {
            _context.Favoris.Remove(favori);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(int utilisateurId, int articleId)
    {
        return await _context.Favoris
            .AnyAsync(f => f.UtilisateurId == utilisateurId && f.ArticleId == articleId); // Changé de LivreId à ArticleId
    }
}