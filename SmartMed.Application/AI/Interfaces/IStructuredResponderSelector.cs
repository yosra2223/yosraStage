using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.AI.Interfaces
{
    public interface IStructuredResponderSelector
    {
        IStructuredResponder Select(string modelId);
    }

}
