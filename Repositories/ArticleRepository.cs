using BibliothequeWeb.Data;
using BibliothequeWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace BibliothequeWeb.Repositories;

/// <summary>
/// Implémentation du repository pour la gestion des articles
/// </summary>
public class ArticleRepository : IArticleRepository
{
    private readonly ApplicationDbContext _context;

    public ArticleRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Article?> GetByIdAsync(int id)
    {
        return await _context.Articles
            .Include(a => a.Categorie)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<IEnumerable<Article>> GetAllAsync()
    {
        return await _context.Articles
            .Include(a => a.Categorie)
            .OrderBy(a => a.Titre)
            .ToListAsync();
    }

    public async Task<IEnumerable<Article>> GetByCategorieIdAsync(int categorieId)
    {
        return await _context.Articles
            .Include(a => a.Categorie)
            .Where(a => a.CategorieId == categorieId)
            .OrderBy(a => a.Titre)
            .ToListAsync();
    }

    public async Task<IEnumerable<Article>> SearchAsync(string searchTerm)
    {
        return await _context.Articles
            .Include(a => a.Categorie)
            .Where(a => a.Titre.Contains(searchTerm) ||
                       (a.Auteur != null && a.Auteur.Contains(searchTerm)) ||
                       (a.Description != null && a.Description.Contains(searchTerm)))
            .OrderBy(a => a.Titre)
            .ToListAsync();
    }

    public async Task<Article> AddAsync(Article article)
    {
        _context.Articles.Add(article);
        await _context.SaveChangesAsync();
        return article;
    }

    public async Task UpdateAsync(Article article)
    {
        _context.Articles.Update(article);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var article = await GetByIdAsync(id);
        if (article != null)
        {
            _context.Articles.Remove(article);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Articles.AnyAsync(a => a.Id == id);
    }
}
