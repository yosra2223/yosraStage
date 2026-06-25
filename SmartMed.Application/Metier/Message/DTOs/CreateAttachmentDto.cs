using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Message.DTOs
{
    public class CreateAttachmentDto
    {
        public string? NomFichier { get; set; }
        public string? CheminFichier { get; set; }
        public string? TypeFichier { get; set; }
    }

}
