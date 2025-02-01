using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Domain.DTOs
{
    public class TypeBTriangularRelativeLimitOfErrorDTO : TypeInputParameterDTO
    {
        public override DistributionBaseDTO Distribution { get; set; } = new DistributionTriangularDTO();
        public double RelativeLimitOfError { get; set; }
        public double MinimumLimitOfError { get; set; }

        public TypeBTriangularRelativeLimitOfErrorDTO()
        {
        }
    }
}
