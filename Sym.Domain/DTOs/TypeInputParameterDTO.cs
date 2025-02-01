using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Sym.Domain.DTOs
{
    [JsonPolymorphic]
    [JsonDerivedType(typeof(TypeADTO), "TypeA")]
    [JsonDerivedType(typeof(TypeBExpandedUncertaintyDTO), "ExpandedUncertainty")]
    [JsonDerivedType(typeof(TypeBLimitOfErrorDTO), "LimitOfError")]
    [JsonDerivedType(typeof(TypeBNormalProbabilityDistributionDTO), "NormalProbabilityDistribution")]
    [JsonDerivedType(typeof(TypeBNormalRelativeLimitOfErrorDTO), "NormalRelativeLimitOfError")]
    [JsonDerivedType(typeof(TypeBRectangularProbabilityDistributionDTO), "RectangularProbabilityDistribution")]
    [JsonDerivedType(typeof(TypeBRectangularRelativeLimitOfErrorDTO), "RectangularRelativeLimitOfError")]
    [JsonDerivedType(typeof(TypeBStandardUncertaintyDTO), "StandardUncertainty")]
    [JsonDerivedType(typeof(TypeBTriangularProbabilityDistributionDTO), "TriangularProbabilityDistribution")]
    [JsonDerivedType(typeof(TypeBTriangularRelativeLimitOfErrorDTO), "TriangularRelativeLimitOfError")]
    public abstract class TypeInputParameterDTO:TypeParameterBaseDTO
    {
        public double DoF { get; set; }
        public double Value { get; set; }
        public double StandardUncertainty { get; set; }
        public double SensitivityCoeff { get; set; }
        public double UncertaintyContribution { get; set; }
        public double RelativeContribution { get; set; }
        public abstract DistributionBaseDTO Distribution { get; set; }
    }
}
