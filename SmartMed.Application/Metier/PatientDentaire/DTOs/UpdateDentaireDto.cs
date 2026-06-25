using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.PatientDentaire.DTOs
{
    public record UpdateDentaireDto(string ScoreDouleur, string ScoreUrgence, string ScoreMobilite, string ScoreSaignement, string DescriptionActe, string Complications, string RecommandationsSuivi, string TagsDentaire, string CommentaireMedecin);
}
