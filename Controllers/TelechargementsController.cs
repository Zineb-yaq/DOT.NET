using Microsoft.AspNetCore.Mvc;
using BibliothequeWeb.Services;
using BibliothequeWeb.Helpers;

namespace BibliothequeWeb.Controllers;

/// <summary>
/// Controller pour la gestion des téléchargements
/// </summary>
public class TelechargementsController : Controller
{
    private readonly ITelechargementService _telechargementService;
    private readonly IArticleService _articleService;

    public TelechargementsController(
        ITelechargementService telechargementService,
        IArticleService articleService)
    {
        _telechargementService = telechargementService;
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

        var telechargements = await _telechargementService.GetByUserIdAsync(userId.Value);
        return View(telechargements);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Download(int articleId)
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

        var article = await _articleService.GetByIdAsync(articleId);
        if (article == null || string.IsNullOrEmpty(article.FichierPdf))
        {
            return NotFound();
        }

        // Enregistrer le téléchargement
        var adresseIp = HttpContext.Connection.RemoteIpAddress?.ToString();
        await _telechargementService.RecordDownloadAsync(userId.Value, articleId, adresseIp);

        // Retourner le fichier
        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", article.FichierPdf.TrimStart('/'));
        if (!System.IO.File.Exists(filePath))
        {
            return NotFound();
        }

        var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
        var fileName = Path.GetFileName(filePath);

        return File(fileBytes, "application/pdf", fileName);
    }
}

