using BibliothequeWeb.Models;

namespace BibliothequeWeb.Repositories;

/// <summary>
/// Compatibility interface: legacy `ILivreRepository` forwards to `IArticleRepository`.
/// </summary>
public interface ILivreRepository : IArticleRepository
{
}

