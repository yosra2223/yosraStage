using System;

namespace SmartMed.Application.Metier.RendezVous.DTOs
{
    public class RendezVousDto
    {
        public int Id { get; set; }
        public int IdPatient { get; set; }
        public int IdCabinet { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool Closed { get; set; }
        public string? Note { get; set; }

        private int? _idConsultation;
        public int? IdConsultation
        {
            get => _idConsultation;
            set => _idConsultation = (value == 0 ? null : value);
        }
    }
}
