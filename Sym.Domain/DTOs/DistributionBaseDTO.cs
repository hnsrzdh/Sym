using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;
using System.Drawing;

namespace Sym.Domain.DTOs
{
    [JsonPolymorphic]
    [JsonDerivedType(typeof(DistributionAutomaticDTO), "Automatic")]
    [JsonDerivedType(typeof(DistributionNormalDTO), "Normal")]
    [JsonDerivedType(typeof(DistributionRectangularDTO), "Rectangular")]
    [JsonDerivedType(typeof(DistributionTrapezoidalDTO), "Trapezoidal")]
    [JsonDerivedType(typeof(DistributionTriangularDTO), "Triangular")]
    public abstract class DistributionBaseDTO
    {
        public double CoverageFactor { get; set; }
    }
}
