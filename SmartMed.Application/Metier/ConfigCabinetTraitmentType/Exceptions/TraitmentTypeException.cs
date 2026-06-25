using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.ConfigCabinetTraitmentType.Exceptions

{

    public class TraitmentTypeException : Exception
    {
        public TraitmentTypeErrorCode ErrorCode { get; }

        public TraitmentTypeException(
            TraitmentTypeErrorCode errorCode,
            string message)
            : base(message)
        {
            ErrorCode = errorCode;
        }
    }


}