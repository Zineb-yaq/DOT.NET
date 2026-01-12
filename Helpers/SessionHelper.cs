using BibliothequeWeb.Models;

namespace BibliothequeWeb.Helpers;

/// <summary>
/// Helper pour gérer les sessions utilisateur
/// </summary>
public static class SessionHelper
{
    private const string UserIdKey = "UserId";
    private const string UserEmailKey = "UserEmail";
    private const string UserNameKey = "UserName";
    private const string UserRoleKey = "UserRole";

    public static void SetUserSession(ISession session, Compte compte, string role)
    {
        session.SetInt32(UserIdKey, compte.Id);
        session.SetString(UserEmailKey, compte.Email);
        session.SetString(UserNameKey, compte.Nom);
        session.SetString(UserRoleKey, role);
        
        // IMPORTANT: Définir l'activité immédiatement lors de la connexion
        UpdateLastActivity(session);
    }

    public static void ClearUserSession(ISession session)
    {
        // Sauvegarder les informations pour le logging si nécessaire
        var userId = GetUserId(session);
        var userEmail = GetUserEmail(session);
        var userName = GetUserName(session);
        var userRole = GetUserRole(session);
        
        // Supprimer toutes les clés de session utilisateur
        session.Remove(UserIdKey);
        session.Remove(UserEmailKey);
        session.Remove(UserNameKey);
        session.Remove(UserRoleKey);
        
        // Supprimer d'autres clés de session si elles existent
        RemoveSessionKey(session, "CartItems");
        RemoveSessionKey(session, "LastActivity");
        RemoveSessionKey(session, "UserPreferences");
        RemoveSessionKey(session, "TempData");
    }
    
    private static void RemoveSessionKey(ISession session, string key)
    {
        try
        {
            session.Remove(key);
        }
        catch
        {
            // Ignorer les erreurs si la clé n'existe pas
        }
    }
    
    public static void UpdateLastActivity(ISession session)
    {
        if (IsAuthenticated(session))
        {
            session.SetString("LastActivity", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        }
    }
    
    public static DateTime? GetLastActivity(ISession session)
    {
        var lastActivityStr = session.GetString("LastActivity");
        if (DateTime.TryParse(lastActivityStr, out DateTime lastActivity))
        {
            return lastActivity;
        }
        return null;
    }
    
    public static bool IsSessionExpired(ISession session, int timeoutMinutes = 30)
    {
        // Si l'utilisateur n'est pas authentifié, pas besoin de vérifier l'expiration
        if (!IsAuthenticated(session))
        {
            return false;
        }
        
        var lastActivity = GetLastActivity(session);
        if (lastActivity.HasValue)
        {
            return DateTime.Now.Subtract(lastActivity.Value).TotalMinutes > timeoutMinutes;
        }
        
        // Si pas de LastActivity mais utilisateur authentifié, considérer comme nouvelle session
        // Mettre à jour l'activité et ne pas expirer
        UpdateLastActivity(session);
        return false;
    }

    public static int? GetUserId(ISession session)
    {
        return session.GetInt32(UserIdKey);
    }

    public static string? GetUserEmail(ISession session)
    {
        return session.GetString(UserEmailKey);
    }

    public static string? GetUserName(ISession session)
    {
        return session.GetString(UserNameKey);
    }

    public static string? GetUserRole(ISession session)
    {
        return session.GetString(UserRoleKey);
    }

    public static bool IsAuthenticated(ISession session)
    {
        return GetUserId(session).HasValue;
    }

    public static bool IsAdmin(ISession session)
    {
        return GetUserRole(session) == "Admin";
    }
}

