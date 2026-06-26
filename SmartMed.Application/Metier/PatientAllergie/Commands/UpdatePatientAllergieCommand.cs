using MediatR;
using SmartMed.Application.Metier.PatientAllergie.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientAllergie.Commands
{
    public class UpdatePatientAllergieCommand : IRequest<bool>
    {
        [JsonIgnore] // <-- important
        public int Id { get; set; }              // Id de l'allergie à mettre à jour
        public string TypeAllergie { get; set; } // Exemple: "alimentaire", "médicament", etc.
        public string Substance { get; set; }    // Substance responsable de l'allergie
        public string Reaction { get; set; }     // Réaction du patient
        public string Gravite { get; set; }      // Gravité de l'allergie
        public string NomPatient { get; set; }   // Nom du patient
    }
}
