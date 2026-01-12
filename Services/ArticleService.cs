using BibliothequeWeb.Models;
using BibliothequeWeb.Repositories;

namespace BibliothequeWeb.Services;

/// <summary>
/// Service pour la gestion des articles
/// </summary>
public class ArticleService : IArticleService
{
    private readonly IArticleRepository _articleRepository;

    public ArticleService(IArticleRepository articleRepository)
    {
        _articleRepository = articleRepository;
    }

    public async Task<Article?> GetByIdAsync(int id)
    {
        return await _articleRepository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<Article>> GetAllAsync()
    {
        return await _articleRepository.GetAllAsync();
    }

    public async Task<IEnumerable<Article>> GetByCategorieIdAsync(int categorieId)
    {
        return await _articleRepository.GetByCategorieIdAsync(categorieId);
    }

    public async Task<IEnumerable<Article>> SearchAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return await GetAllAsync();

        return await _articleRepository.SearchAsync(searchTerm);
    }

    public async Task<Article> CreateAsync(Article article)
    {
        return await _articleRepository.AddAsync(article);
    }

    public async Task UpdateAsync(Article article)
    {
        await _articleRepository.UpdateAsync(article);
    }

    public async Task DeleteAsync(int id)
    {
        await _articleRepository.DeleteAsync(id);
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _articleRepository.ExistsAsync(id);
    }
}
