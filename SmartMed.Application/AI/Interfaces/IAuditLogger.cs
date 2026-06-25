using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.AI.Interfaces
{
    namespace SmartMed.Application.AI.Audit
    {
        public interface IAuditLogger
        {
            Task LogAsync(string table, string type, string key, object data, string engine = "Unknown");
        }

    }

}
