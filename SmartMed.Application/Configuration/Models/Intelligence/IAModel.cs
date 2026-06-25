namespace SmartMed.Application.Configuration.Models.Intelligence
{
    public class IAModel
    {
        public int ModelId { get; set; }
        public string Name { get; set; }
        public string Version { get; set; }
        public string Source { get; set; }
        public bool IsActive { get; set; }
        public DateTime RegisteredAt { get; set; }
    }
}