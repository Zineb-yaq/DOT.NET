using BibliothequeWeb.Data;
using BibliothequeWeb.Models;

namespace BibliothequeWeb.Repositories;

/// <summary>
/// Legacy wrapper: keep `LivreRepository` for compatibility and forward
/// operations to the `ArticleRepository` implementation via inheritance.
/// </summary>
public class LivreRepository : ArticleRepository, ILivreRepository
{
    public LivreRepository(ApplicationDbContext context) : base(context)
    {
    }
}

