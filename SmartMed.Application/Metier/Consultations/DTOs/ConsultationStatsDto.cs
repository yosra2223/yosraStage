namespace SmartMed.Application.Metier.Consultations.DTOs
{
    public class ConsultationStatsDto
    {
        public int TotalConsultations { get; set; }
        public int ClosedConsultations { get; set; }
        public int OpenConsultations { get; set; }
        public string? FilterApplied { get; set; }

        public int Doublons { get; set; }
        public int ClosedWithoutEndDate { get; set; }
        public int OpenWithBadEndDate { get; set; }
        public int BadRestDays { get; set; }

        public string? DoctorName { get; set; }
    }

}
