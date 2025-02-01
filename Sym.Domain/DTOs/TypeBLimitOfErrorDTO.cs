using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Domain.DTOs
{
    public class TypeBLimitOfErrorDTO : TypeInputParameterDTO
    {
        public override DistributionBaseDTO Distribution { get; set; } = new DistributionRectangularDTO();
        public double LimitOfError { get; set; }

        public TypeBLimitOfErrorDTO()
        {
        }
    }
 
}
