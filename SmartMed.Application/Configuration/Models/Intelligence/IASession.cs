namespace SmartMed.Application.Configuration.Models.Intelligence
{
    public class IASession
    {
        public Guid SessionId { get; set; }
        public string UserReference { get; set; }
        public DateTime StartedAt { get; set; }
        public string Context { get; set; }
    }
}