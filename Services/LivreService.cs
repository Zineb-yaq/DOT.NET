using BibliothequeWeb.Repositories;

namespace BibliothequeWeb.Services;

/// <summary>
/// Legacy wrapper service: keep `LivreService` available and reuse
/// `ArticleService` implementation.
/// </summary>
public class LivreService : ArticleService, ILivreService
{
    public LivreService(IArticleRepository articleRepository) : base(articleRepository)
    {
    }
}

