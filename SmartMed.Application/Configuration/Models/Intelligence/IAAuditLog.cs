using System.ComponentModel.DataAnnotations.Schema;

namespace SmartMed.Application.Configuration.Models.Intelligence
{
    public class IAAuditLog
    {
        public int AuditId { get; set; }               // Clé primaire
        public string TableName { get; set; }          // Table concernée
        public string Type { get; set; }               // Type d’opération : Insert, Update, Delete
        public DateTime DateTime { get; set; }         // Timestamp
        public string NewValues { get; set; }          // Contenu inséré ou modifié
        public string PrimaryKey { get; set; }         // Identifiant lié (optionnel mais utile)

        public string Prompt { get; set; }
        public string RawResponse { get; set; }
        public string Engine { get; set; }

    }

}