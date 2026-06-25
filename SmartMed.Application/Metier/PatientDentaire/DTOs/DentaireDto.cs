using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientDentaire.DTOs
{
    public record DentaireDto(int Id, int IdConsultation, int IdPatient, int IdMedecin, string TypeActeDentaire, string DentCible, string LocalisationDentaire, string SurfaceDentaire, string EtatDentaire, string ScoreDouleur, string ScoreUrgence, string ScoreMobilite, string ScoreSaignement, string DescriptionActe, string Complications, string RecommandationsSuivi, DateTime DateActe, string DocumentPath, string TagsDentaire, string CommentaireMedecin, DateTime DateSaisie);
}
