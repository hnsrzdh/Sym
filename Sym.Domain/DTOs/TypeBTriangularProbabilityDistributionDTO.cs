using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Domain.DTOs
{
    public class TypeBTriangularProbabilityDistributionDTO : TypeInputParameterDTO
    {
        public override DistributionBaseDTO Distribution { get; set; } = new DistributionTriangularDTO();
        public double HalfWidthOfLimit { get; set; }
        public double RelativeErrorOfUncertainty { get; set; }


        public TypeBTriangularProbabilityDistributionDTO()
        {
        }
    }

}
