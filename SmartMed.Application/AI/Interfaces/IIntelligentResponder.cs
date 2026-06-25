using System.Threading.Tasks;
using SmartMed.Application.AI.Models;

namespace SmartMed.Application.AI.Interfaces
{
    /// <summary>
    /// Interface pour les moteurs IA capables de répondre à un prompt.
    /// Permet d’obtenir une réponse brute, nettoyée ou structurée.
    /// </summary>
    public interface IIntelligentResponder
    {
        /// <summary>
        /// Retourne la réponse IA nettoyée (texte uniquement, sans métadonnées).
        /// </summary>
        Task<string> GetResponseAsync(string prompt);

        /// <summary>
        /// Retourne la réponse brute du moteur IA (JSON, stream ou texte brut).
        /// Utile pour debug, fallback ou parsing personnalisé.
        /// </summary>
        Task<string> GetRawResponseAsync(string prompt);

        /// <summary>
        /// Retourne une réponse complète avec traçabilité (moteur, durée, tokens…).
        /// Utilisée pour l’audit, le scoring et la persistance.
        /// </summary>
        Task<IAResponseRecord> GetStructuredResponseAsync(string prompt);
    }

    /// <summary>
    /// Interface dédiée aux moteurs IA utilisés dans SmartMedEngine.
    /// Elle hérite de IIntelligentResponder pour garantir la compatibilité.
    /// </summary>
    public interface IStructuredResponder : IIntelligentResponder
    {
        // Hérite de toutes les méthodes : GetResponseAsync, GetRawResponseAsync, GetStructuredResponseAsync
    }
}
