using BibliothequeWeb.Models;

namespace BibliothequeWeb.Services;

/// <summary>
/// Compatibility interface: keep `ILivreService` for legacy code while delegating
/// to the new `IArticleService` contract.
/// </summary>
public interface ILivreService : IArticleService
{
}
