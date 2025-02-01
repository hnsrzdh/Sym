using AutoMapper;
using MathNet.Numerics.Distributions;
using Sym.Core.UseCases;
using Sym.Domain.DTOs;
using Sym.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Core.Mapping
{
    public class DistributionConverter : ITypeConverter<DistributionBaseDTO, DistributionBase>
    {
        public DistributionBase Convert(DistributionBaseDTO source, DistributionBase destination, ResolutionContext context)
        {
            return source switch
            {
                DistributionNormalDTO => new DistributionNormal { CoverageFactor = source.CoverageFactor },
                DistributionAutomaticDTO => new DistributionAutomatic { CoverageFactor = source.CoverageFactor },
                DistributionRectangularDTO => new DistributionRectangular { CoverageFactor = source.CoverageFactor },
                DistributionTrapezoidalDTO => new DistributionTrapezoidal { CoverageFactor = source.CoverageFactor, ShapeFactor = (source as DistributionTrapezoidalDTO).ShapeFactor },
                DistributionTriangularDTO => new DistributionTriangular { CoverageFactor = source.CoverageFactor },
                _ => throw new Exception("Unknown Distribution Type")
            };
        }
    }
}
