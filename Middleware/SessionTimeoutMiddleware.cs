using BibliothequeWeb.Helpers;

namespace BibliothequeWeb.Middleware;

/// <summary>
/// Middleware pour gérer l'expiration automatique des sessions
/// </summary>
public class SessionTimeoutMiddleware
{
    private readonly RequestDelegate _next;
    private readonly int _timeoutMinutes;

    public SessionTimeoutMiddleware(RequestDelegate next, int timeoutMinutes = 30)
    {
        _next = next;
        _timeoutMinutes = timeoutMinutes;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Ignorer le middleware pour certaines routes
        var path = context.Request.Path.Value?.ToLower();
        var ignoredPaths = new[] { "/auth/login", "/auth/register", "/auth/logout", "/", "/home" };
        
        if (ignoredPaths.Any(p => path?.StartsWith(p) == true))
        {
            await _next(context);
            return;
        }
        
        // Vérifier si l'utilisateur est authentifié
        if (SessionHelper.IsAuthenticated(context.Session))
        {
            // Vérifier si la session a expiré
            if (SessionHelper.IsSessionExpired(context.Session, _timeoutMinutes))
            {
                // Session expirée - nettoyer et rediriger
                SessionHelper.ClearUserSession(context.Session);
                context.Session.Clear();
                
                // Si c'est une requête AJAX, retourner un statut 401
                if (IsAjaxRequest(context.Request))
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("Session expirée");
                    return;
                }
                
                // Rediriger vers la page de connexion avec un message
                context.Response.Redirect("/Auth/Login?expired=true");
                return;
            }
            
            // Mettre à jour l'activité de la session
            SessionHelper.UpdateLastActivity(context.Session);
        }

        await _next(context);
    }

    private static bool IsAjaxRequest(HttpRequest request)
    {
        return request.Headers["X-Requested-With"] == "XMLHttpRequest" ||
               request.Headers["Content-Type"].ToString().Contains("application/json");
    }
}