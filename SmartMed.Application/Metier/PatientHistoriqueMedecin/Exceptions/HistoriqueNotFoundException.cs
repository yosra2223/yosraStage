using System;

namespace SmartMed.Application.Metier.PatientHistoriqueMedecin.Exceptions
{
    
        public class HistoriqueNotFoundException : 
        Exception { public HistoriqueNotFoundException(int id) : base($"Historique avec Id {id} introuvable.") { }
    }
}
