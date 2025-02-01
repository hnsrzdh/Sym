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
    public class DistributionDTOConverter : ITypeConverter<DistributionBase, DistributionBaseDTO>
    {
        public DistributionBaseDTO Convert(DistributionBase source, DistributionBaseDTO destination, ResolutionContext context)
        {
            return source switch
            {
                DistributionNormal => new DistributionNormalDTO { CoverageFactor=source.CoverageFactor },
                DistributionAutomatic => new DistributionAutomaticDTO { CoverageFactor = source.CoverageFactor },
                DistributionRectangular => new DistributionRectangularDTO { CoverageFactor = source.CoverageFactor },
                DistributionTrapezoidal => new DistributionTrapezoidalDTO { CoverageFactor = source.CoverageFactor, ShapeFactor=(source as DistributionTrapezoidal).ShapeFactor },
                DistributionTriangular => new DistributionTriangularDTO { CoverageFactor = source.CoverageFactor },
                _ => throw new Exception("Unknown Distribution Type")
            };
        }
    }
}
