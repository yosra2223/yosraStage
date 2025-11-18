using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Common.Models
{
    public class JwtTokenResult
    {
        public string? Token { get; set; }
        public DateTime Expiration { get; set; }
    }
}

