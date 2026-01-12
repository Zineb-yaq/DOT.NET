using Microsoft.AspNetCore.Mvc;
using BibliothequeWeb.Services;
using BibliothequeWeb.Helpers;

namespace BibliothequeWeb.Controllers;

/// <summary>
/// Controller pour la gestion des favoris
/// </summary>
public class FavorisController : Controller
{
    private readonly IFavoriService _favoriService;
    private readonly IArticleService _articleService;

    public FavorisController(IFavoriService favoriService, IArticleService articleService)
    {
        _favoriService = favoriService;
        _articleService = articleService;
    }

    public async Task<IActionResult> Index()
    {
        if (!SessionHelper.IsAuthenticated(HttpContext.Session))
        {
            return RedirectToAction("Login", "Auth");
        }

        var userId = SessionHelper.GetUserId(HttpContext.Session);
        if (!userId.HasValue)
        {
            return RedirectToAction("Login", "Auth");
        }

        var favoris = await _favoriService.GetByUserIdAsync(userId.Value);
        return View(favoris);
    }

    [HttpPost]
    public async Task<IActionResult> AddAjax(int articleId)
    {
        if (!SessionHelper.IsAuthenticated(HttpContext.Session))
        {
            return Json(new { success = false, message = "Non authentifié" });
        }

        var userId = SessionHelper.GetUserId(HttpContext.Session);
        if (!userId.HasValue)
        {
            return Json(new { success = false, message = "Utilisateur non trouvé" });
        }

        var article = await _articleService.GetByIdAsync(articleId);
        if (article == null)
        {
            return Json(new { success = false, message = "Article non trouvé" });
        }

        var exists = await _favoriService.IsFavoriAsync(userId.Value, articleId);
        if (exists)
        {
            return Json(new { success = false, message = "Déjà en favoris" });
        }

        try
        {
            await _favoriService.AddAsync(userId.Value, articleId);
            return Json(new { success = true, message = "Ajouté aux favoris" });
        }
        catch (Exception)
        {
            return Json(new { success = false, message = "Erreur lors de l'ajout" });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Check(int articleId)
    {
        if (!SessionHelper.IsAuthenticated(HttpContext.Session))
        {
            return Json(new { isFavori = false });
        }

        var userId = SessionHelper.GetUserId(HttpContext.Session);
        if (!userId.HasValue)
        {
            return Json(new { isFavori = false });
        }

        var isFavori = await _favoriService.IsFavoriAsync(userId.Value, articleId);
        if (isFavori)
        {
            var favori = await _favoriService.GetByUserAndArticleAsync(userId.Value, articleId);
            return Json(new { isFavori = true, favoriId = favori?.Id });
        }

        return Json(new { isFavori = false });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int favoriId)
    {
        if (!SessionHelper.IsAuthenticated(HttpContext.Session))
        {
            TempData["ErrorMessage"] = "Vous devez être connecté pour effectuer cette action.";
            return RedirectToAction("Login", "Auth");
        }

        try
        {
            await _favoriService.RemoveAsync(favoriId);
            TempData["SuccessMessage"] = "Article retiré de vos favoris avec succès !";
        }
        catch (Exception)
        {
            TempData["ErrorMessage"] = "Erreur lors de la suppression du favori.";
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> RemoveAjax(int favoriId)
    {
        if (!SessionHelper.IsAuthenticated(HttpContext.Session))
        {
            return Json(new { success = false, message = "Non authentifié" });
        }

        try
        {
            await _favoriService.RemoveAsync(favoriId);
            return Json(new { success = true, message = "Retiré des favoris" });
        }
        catch (Exception)
        {
            return Json(new { success = false, message = "Erreur lors de la suppression" });
        }
    }
}