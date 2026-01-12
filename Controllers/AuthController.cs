using Microsoft.AspNetCore.Mvc;
using BibliothequeWeb.Models;
using BibliothequeWeb.Services;
using BibliothequeWeb.Helpers;

namespace BibliothequeWeb.Controllers;

/// <summary>
/// Controller pour l'authentification (Login/Logout)
/// </summary>
public class AuthController : Controller
{
    private readonly IAuthentificationService _authService;

    public AuthController(IAuthentificationService authService)
    {
        _authService = authService;
    }

    [HttpGet]
    public IActionResult Login(bool expired = false)
    {
        if (SessionHelper.IsAuthenticated(HttpContext.Session))
        {
            return RedirectToAction("Index", "Home");
        }
        
        if (expired)
        {
            ViewBag.Warning = "Votre session a expiré. Veuillez vous reconnecter.";
        }
        
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string email, string motDePasse)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(motDePasse))
        {
            ViewBag.Error = "Email et mot de passe sont requis";
            return View();
        }

        var compte = await _authService.LoginAsync(email, motDePasse);
        if (compte == null)
        {
            ViewBag.Error = "Email ou mot de passe incorrect";
            return View();
        }

        var role = _authService.GetUserRole(compte);
        SessionHelper.SetUserSession(HttpContext.Session, compte, role);

        if (role == "Admin")
        {
            return RedirectToAction("Dashboard", "Admin");
        }

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        // Récupérer les informations utilisateur avant de nettoyer la session
        var userName = SessionHelper.GetUserName(HttpContext.Session);
        var userRole = SessionHelper.GetUserRole(HttpContext.Session);
        
        // Nettoyer complètement la session
        SessionHelper.ClearUserSession(HttpContext.Session);
        
        // Optionnel : Invalider complètement la session
        HttpContext.Session.Clear();
        
        // Message de confirmation
        TempData["SuccessMessage"] = $"Au revoir {userName} ! Vous avez été déconnecté(e) avec succès.";
        
        // Log de la déconnexion (optionnel)
        // _logger.LogInformation("User {UserName} with role {UserRole} logged out at {Time}", 
        //     userName, userRole, DateTime.Now);
        
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult AutoLogout()
    {
        if (SessionHelper.IsAuthenticated(HttpContext.Session))
        {
            var userName = SessionHelper.GetUserName(HttpContext.Session);
            SessionHelper.ClearUserSession(HttpContext.Session);
            HttpContext.Session.Clear();
            
            TempData["InfoMessage"] = $"Vous avez été déconnecté(e) automatiquement pour des raisons de sécurité.";
        }
        
        return RedirectToAction("Login");
    }
    
    [HttpPost]
    public IActionResult KeepAlive()
    {
        if (SessionHelper.IsAuthenticated(HttpContext.Session))
        {
            SessionHelper.UpdateLastActivity(HttpContext.Session);
            return Json(new { success = true, message = "Session mise à jour" });
        }
        
        return Json(new { success = false, message = "Session expirée" });
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(Utilisateur utilisateur)
    {
        // S'assurer que le Role est défini
        if (string.IsNullOrEmpty(utilisateur.Role))
        {
            utilisateur.Role = "Utilisateur";
        }

        // S'assurer que le Discriminator est défini
        if (string.IsNullOrEmpty(utilisateur.Discriminator))
        {
            utilisateur.Discriminator = "Utilisateur";
        }

        // Réinitialiser le ModelState pour le Discriminator et Role car ils sont cachés
        ModelState.Remove("Discriminator");
        ModelState.Remove("Role");

        if (!ModelState.IsValid)
        {
            return View(utilisateur);
        }

        try
        {
            var success = await _authService.RegisterAsync(utilisateur);
            if (!success)
            {
                ViewBag.Error = "Cet email est déjà utilisé";
                return View(utilisateur);
            }

            ViewBag.Success = "Inscription réussie. Vous pouvez maintenant vous connecter.";
            return View("Login");
        }
        catch (Exception ex)
        {
            ViewBag.Error = $"Une erreur est survenue lors de l'inscription : {ex.Message}";
            return View(utilisateur);
        }
    }
}

