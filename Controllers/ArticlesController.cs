using Microsoft.AspNetCore.Mvc;
using BibliothequeWeb.Models;
using BibliothequeWeb.Services;
using BibliothequeWeb.Helpers;
using BibliothequeWeb.Attributes;

namespace BibliothequeWeb.Controllers;

/// <summary>
/// Controller pour la gestion des articles (CRUD Admin)
/// </summary>
[AdminOnly]
public class ArticlesController : Controller
{
    private readonly IArticleService _articleService;
    private readonly ICategorieService _categorieService;

    public ArticlesController(IArticleService articleService, ICategorieService categorieService)
    {
        _articleService = articleService;
        _categorieService = categorieService;
    }

    private bool IsAdmin()
    {
        return SessionHelper.IsAdmin(HttpContext.Session);
    }

    public async Task<IActionResult> Index()
    {
        if (!IsAdmin())
        {
            return RedirectToAction("Login", "Auth");
        }

        var articles = await _articleService.GetAllAsync();
        return View(articles);
    }

    public async Task<IActionResult> Details(int id)
    {
        if (!IsAdmin())
        {
            return RedirectToAction("Login", "Auth");
        }

        var article = await _articleService.GetByIdAsync(id);
        if (article == null)
        {
            return NotFound();
        }

        return View(article);
    }

    public async Task<IActionResult> Create()
    {
        if (!IsAdmin())
        {
            return RedirectToAction("Login", "Auth");
        }

        var categories = await _categorieService.GetAllAsync();
        ViewBag.Categories = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(categories, "Id", "Nom");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Article article, IFormFile? fichierPdf, IFormFile? imageCouverture)
    {
        if (!IsAdmin())
        {
            return RedirectToAction("Login", "Auth");
        }

        if (ModelState.IsValid)
        {
            // Gestion de l'upload du fichier PDF
            if (fichierPdf != null && fichierPdf.Length > 0)
            {
                var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                if (!Directory.Exists(uploadsPath))
                {
                    Directory.CreateDirectory(uploadsPath);
                }

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(fichierPdf.FileName);
                var filePath = Path.Combine(uploadsPath, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await fichierPdf.CopyToAsync(stream);
                }
                article.FichierPdf = $"/uploads/{fileName}";
            }

            // Gestion de l'upload de l'image
            if (imageCouverture != null && imageCouverture.Length > 0)
            {
                var imageUploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images"); // Changé le nom de la variable
                if (!Directory.Exists(imageUploadsPath))
                {
                    Directory.CreateDirectory(imageUploadsPath);
                }

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageCouverture.FileName);
                var filePath = Path.Combine(imageUploadsPath, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageCouverture.CopyToAsync(stream);
                }
                article.ImageCouverture = $"/images/{fileName}";
            }

            await _articleService.CreateAsync(article);
            return RedirectToAction(nameof(Index));
        }

        // AJOUTÉ : Retourner la vue avec les erreurs de validation
        var categories = await _categorieService.GetAllAsync();
        ViewBag.Categories = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(categories, "Id", "Nom", article.CategorieId);
        return View(article); // Cette ligne manquait
    }

    public async Task<IActionResult> Edit(int id)
    {
        if (!IsAdmin())
        {
            return RedirectToAction("Login", "Auth");
        }

        var article = await _articleService.GetByIdAsync(id);
        if (article == null)
        {
            return NotFound();
        }

        var categories = await _categorieService.GetAllAsync();
        ViewBag.Categories = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(categories, "Id", "Nom", article.CategorieId);
        return View(article);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Article article, IFormFile? fichierPdf, IFormFile? imageCouverture)
    {
        if (!IsAdmin())
        {
            return RedirectToAction("Login", "Auth");
        }

        if (id != article.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            // Gestion de l'upload du fichier PDF
            if (fichierPdf != null && fichierPdf.Length > 0)
            {
                var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                if (!Directory.Exists(uploadsPath))
                {
                    Directory.CreateDirectory(uploadsPath);
                }

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(fichierPdf.FileName);
                var filePath = Path.Combine(uploadsPath, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await fichierPdf.CopyToAsync(stream);
                }
                article.FichierPdf = $"/uploads/{fileName}";
            }

            // Gestion de l'upload de l'image
            if (imageCouverture != null && imageCouverture.Length > 0)
            {
                var imageUploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images"); // Changé le nom de la variable
                if (!Directory.Exists(imageUploadsPath))
                {
                    Directory.CreateDirectory(imageUploadsPath);
                }

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageCouverture.FileName);
                var filePath = Path.Combine(imageUploadsPath, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageCouverture.CopyToAsync(stream);
                }
                article.ImageCouverture = $"/images/{fileName}";
            }

            await _articleService.UpdateAsync(article);
            return RedirectToAction(nameof(Index));
        }

        var categories = await _categorieService.GetAllAsync();
        ViewBag.Categories = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(categories, "Id", "Nom", article.CategorieId);
        return View(article);
    }

    public async Task<IActionResult> Delete(int id)
    {
        if (!IsAdmin())
        {
            return RedirectToAction("Login", "Auth");
        }

        var article = await _articleService.GetByIdAsync(id);
        if (article == null)
        {
            return NotFound();
        }

        return View(article);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (!IsAdmin())
        {
            return RedirectToAction("Login", "Auth");
        }

        await _articleService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}