using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMed.Application.Metier.ConfigCabinetTraitmentType.Exceptions
{
    
        public enum TraitmentTypeErrorCode
        {
            None = 0,

            TraitmentTypeNotFound = 1,
            TraitmentTypeAlreadyExists = 2,

            DatabaseError = 10,
            ValidationError = 11
        }
    }

