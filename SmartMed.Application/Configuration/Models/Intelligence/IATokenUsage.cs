using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartMed.Application.Configuration.Models.Intelligence
{
    public class IATokenUsage
    {
        [Key]
        public int UsageId { get; set; }

        public int ResponseId { get; set; }         

        public int PromptTokens { get; set; }
        public int ResponseTokens { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int TotalTokens { get; private set; }  //  Calculé en base : Prompt + Response
    }
}
