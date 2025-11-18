using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Configuration.Models.Intelligence
{
    public class IAModelOptions
    {
        public int Id { get; set; }                     // Clé primaire
        public string Name { get; set; }
        public string SystemPrompt { get; set; }
    }

}
