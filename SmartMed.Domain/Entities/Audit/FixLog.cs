namespace SmartMed.Domain.Entities.Audit
{
    public class FixLog
    {
        public string Type { get; set; }           
        public int ConsultationId { get; set; }   
        public string Message { get; set; }        
        public DateTime Timestamp { get; set; }    
    }
}
