using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartMed.Application.Configuration.Models.Intelligence
{
    public class IASimulationRun
    {
        public int RunId { get; set; }
        public int CaseId { get; set; }
        public int ModelId { get; set; }
        public string PromptText { get; set; }
        public string ResponseText { get; set; }
        public float Score { get; set; }
        public bool Passed { get; set; }
        public DateTime ExecutedAt { get; set; }

        public string VersionTag { get; set; }
         public string Engine { get; set; }

         public string Prompt => PromptText;
         public DateTime CreatedAt => ExecutedAt;

        public static IASimulationRun Create(int caseId, int modelId, string prompt, string response, float score, bool passed, string versionTag, string engine)
        {
            return new IASimulationRun
            {
                CaseId = caseId,
                ModelId = modelId,
                PromptText = prompt,
                ResponseText = response,
                Score = score,
                Passed = passed,
                ExecutedAt = DateTime.UtcNow,
                VersionTag = versionTag,
                Engine = engine
            };
        }
    }

}
