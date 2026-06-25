using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.Message.DTOs
{
    public class CreateMessageDto
    {
        public int IdExpediteur { get; set; }
        public int IdDestinataire { get; set; }
        public string Sujet { get; set; }
        public string CorpsMessage { get; set; }
        public string TypeMessage { get; set; }
        public string Priorite { get; set; }
        public int? LienConsultation { get; set; }
        public int? LienPatient { get; set; }

        public List<CreateAttachmentDto>? Attachments { get; set; }
    }

}
