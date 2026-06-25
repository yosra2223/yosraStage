namespace SmartMed.Application.Metier.GeneralUnit.DTOs
{
    public class UnitDto

    {
        public int Id { get; set; }   // ⚠️ ajouté
        public string Unit { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int? IdCabinet { get; set; }
    }
}
