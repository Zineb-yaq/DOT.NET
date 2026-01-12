using Microsoft.AspNetCore.Mvc;
using BibliothequeWeb.Services;
using BibliothequeWeb.Helpers;

namespace BibliothequeWeb.Controllers;

/// <summary>
/// Controller principal pour la page d'accueil et le catalogue
/// </summary>
public class HomeController : Controller
{
    private readonly IArticleService _articleService;
    private readonly ICategorieService _categorieService;

    public HomeController(IArticleService articleService, ICategorieService categorieService)
    {
        _articleService = articleService;
        _categorieService = categorieService;
    }

    public async Task<IActionResult> Index(string? search, int? categorieId)
    {
        ViewBag.Categories = await _categorieService.GetAllAsync();

        IEnumerable<Models.Article> articles;

        if (!string.IsNullOrWhiteSpace(search))
        {
            articles = await _articleService.SearchAsync(search);
            ViewBag.SearchTerm = search;
        }
        else if (categorieId.HasValue)
        {
            articles = await _articleService.GetByCategorieIdAsync(categorieId.Value);
            ViewBag.CategorieId = categorieId;
        }
        else
        {
            articles = await _articleService.GetAllAsync();
        }

        return View(articles);
    }

    public async Task<IActionResult> Details(int id)
    {
        var article = await _articleService.GetByIdAsync(id);
        if (article == null)
        {
            return NotFound();
        }

        ViewBag.IsAuthenticated = SessionHelper.IsAuthenticated(HttpContext.Session);
        if (ViewBag.IsAuthenticated)
        {
            ViewBag.UserId = SessionHelper.GetUserId(HttpContext.Session);
        }

        return View(article);
    }
}

