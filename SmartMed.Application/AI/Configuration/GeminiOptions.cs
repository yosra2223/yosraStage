using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.AI.Configuration
{

    public class GeminiOptions
    {
        public string ApiKey { get; set; } = string.Empty;
        public string Endpoint { get; set; } = string.Empty;
        public double Temperature { get; set; } = 0.7;
        public string SystemPrompt { get; set; } = string.Empty;
        public int NumPredict { get; set; } = 512;
        public bool Stream { get; set; } = false;
        public string BaseUrl { get; set; } 
        public int TimeoutSeconds { get; set; } = 30;
    }

}
