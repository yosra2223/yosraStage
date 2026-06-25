namespace SmartMed.Application.Configuration.Models.Intelligence
{
    public class IACorrection
    {
        public int CorrectionId { get; set; }
        public int ResponseId { get; set; }
        public string CorrectedText { get; set; }
        public string CorrectionReason { get; set; }
        public string CorrectedBy { get; set; }
        public DateTime CorrectedAt { get; set; }
    }
}