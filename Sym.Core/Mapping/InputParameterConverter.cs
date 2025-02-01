using AutoMapper;
using Sym.Domain.DTOs;
using Sym.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Core.Mapping
{
    public class InputParameterConverter : ITypeConverter<TypeInputParameterDTO, TypeInputParameter>
    {
        public TypeInputParameter Convert(TypeInputParameterDTO source, TypeInputParameter destination ,ResolutionContext context)
        {

            return source switch
            {
                TypeADTO typeA => context.Mapper.Map<TypeA>(typeA),
                TypeBExpandedUncertaintyDTO typeBExp => context.Mapper.Map<TypeBExpandedUncertainty>(typeBExp),
                TypeBLimitOfErrorDTO typeBLim => context.Mapper.Map<TypeBLimitOfError>(typeBLim),
                TypeBNormalProbabilityDistributionDTO typeBNorm => context.Mapper.Map<TypeBNormalProbabilityDistribution>(typeBNorm),
                TypeBNormalRelativeLimitOfErrorDTO typeBNormRel => context.Mapper.Map<TypeBNormalRelativeLimitOfError>(typeBNormRel),
                TypeBRectangularProbabilityDistributionDTO typeBRect => context.Mapper.Map<TypeBRectangularProbabilityDistribution>(typeBRect),
                TypeBRectangularRelativeLimitOfErrorDTO typeBRectRel => context.Mapper.Map<TypeBRectangularRelativeLimitOfError>(typeBRectRel),
                TypeBTriangularProbabilityDistributionDTO typeBTri => context.Mapper.Map<TypeBTriangularProbabilityDistribution>(typeBTri),
                TypeBTriangularRelativeLimitOfErrorDTO typeBTriRel => context.Mapper.Map<TypeBTriangularRelativeLimitOfError>(typeBTriRel),
                TypeBStandardUncertaintyDTO typeBStd => context.Mapper.Map<TypeBStandardUncertainty>(typeBStd),
                _ => throw new Exception("Unknown Input Parameter Type")
            };

            //TypeInputParameter res = null;
            //if (source.Type == "TypeA")
            //{
            //    var src = source as TypeADTO;
            //    res = new TypeA
            //    {
            //        Observations = src.Observations,
            //        UncertaintyEvaluation = src.UncertaintyEvaluation == "Experimental" ? TypeAUncertaintyEvaluations.Experimental : TypeAUncertaintyEvaluations.PooledEstimate,
            //        StandardDeviation = src.StandardDeviation,
            //    };
            //}
            //else if (source.Type == "ExpandedUncertainty")
            //{
            //    var src = source as TypeBExpandedUncertaintyDTO;
            //    res = new TypeBExpandedUncertainty
            //    {
            //        ExpandedUncertainty = src.ExpandedUncertainty,
            //        CoverageFactor = src.CoverageFactor,
            //    };
            //}
            //else if (source.Type == "LimitOfError")
            //{
            //    var src = source as TypeBLimitOfErrorDTO;
            //    res = new TypeBLimitOfError
            //    {
            //        LimitOfError = src.LimitOfError,
            //    };
            //}
            //else if (source.Type == "NormalProbabilityDistribution")
            //{
            //    var src = source as TypeBNormalProbabilityDistributionDTO;
            //    res = new TypeBNormalProbabilityDistribution
            //    {
            //    };
            //}
            //else if (source.Type == "RectangularProbabilityDistribution")
            //{
            //    var src = source as TypeBRectangularProbabilityDistributionDTO;
            //    res = new TypeBRectangularProbabilityDistribution
            //    {
            //        HalfWidthOfLimit = src.HalfWidthOfLimit,
            //        RelativeErrorOfUncertainty = src.RelativeErrorOfUncertainty,
            //    };
            //}
            //else if (source.Type == "TriangularProbabilityDistribution")
            //{
            //    var src = source as TypeBTriangularProbabilityDistributionDTO;
            //    res = new TypeBTriangularProbabilityDistribution
            //    {
            //        HalfWidthOfLimit = src.HalfWidthOfLimit,
            //        RelativeErrorOfUncertainty = src.RelativeErrorOfUncertainty,
            //    };
            //}
            //else if (source.Type == "NormalRelativeLimitOfError")
            //{
            //    var src = source as TypeBNormalRelativeLimitOfErrorDTO;
            //    res = new TypeBNormalRelativeLimitOfError
            //    {
            //        RelativeStandardUncertainty = src.RelativeStandardUncertainty,
            //        MinimumStandardUncertainty = src.MinimumStandardUncertainty,
            //    };
            //}
            //else if (source.Type == "RectangularRelativeLimitOfError")
            //{
            //    var src = source as TypeBRectangularRelativeLimitOfErrorDTO;
            //    res = new TypeBRectangularRelativeLimitOfError
            //    {
            //        RelativeLimitOfError = src.RelativeLimitOfError,
            //        MinimumLimitOfError = src.MinimumLimitOfError,
            //    };
            //}
            //else if (source.Type == "TriangularRelativeLimitOfError")
            //{
            //    var src = source as TypeBTriangularRelativeLimitOfErrorDTO;
            //    res = new TypeBTriangularRelativeLimitOfError
            //    {
            //        RelativeLimitOfError = src.RelativeLimitOfError,
            //        MinimumLimitOfError = src.MinimumLimitOfError,
            //    };
            //}
            //else if (source.Type == "StandardUncertainty")
            //{
            //    var src = source as TypeBStandardUncertaintyDTO;
            //    res = new TypeBStandardUncertainty
            //    {
            //    };
            //}
            //else
            //    throw new Exception("Unknown Input Parameter Type");


            //res.DoF = source.DoF;
            //res.Value = source.Value;
            //res.StandardUncertainty = source.StandardUncertainty;
            //res.SensitivityCoeff = source.SensitivityCoeff;
            //res.UncertaintyContribution = source.UncertaintyContribution;
            //res.RelativeContribution = source.RelativeContribution;
            //res.Name = source.Name;
            //res.Unit = source.Unit;

            //return res;
        }

    }
}
