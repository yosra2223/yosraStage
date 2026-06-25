using System;

namespace SmartMed.Application.Authentication.DTOs
{
    public class LoginResponseDto
    {
        /// <summary>
        /// Jeton JWT généré pour l'utilisateur.
        /// </summary>
        public string Token { get; set; } = string.Empty;

        /// <summary>
        /// Date d'expiration du jeton.
        /// </summary>
        public DateTime Expiration { get; set; }

        /// <summary>
        /// Nom complet de l'utilisateur (Prefix + Prénom + Nom).
        /// </summary>
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// Rôle métier de l'utilisateur (ex: Médecin, Admin).
        /// </summary>
        public string Role { get; set; } = string.Empty;
    }
}
