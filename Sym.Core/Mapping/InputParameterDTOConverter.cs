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
    public class InputParameterDTOConverter : ITypeConverter<TypeInputParameter, TypeInputParameterDTO>
    {
        public TypeInputParameterDTO Convert(TypeInputParameter source, TypeInputParameterDTO destination ,ResolutionContext context)
        {

            return source switch
            {
                TypeA typeA => context.Mapper.Map<TypeADTO>(typeA),
                TypeBExpandedUncertainty typeBExp => context.Mapper.Map<TypeBExpandedUncertaintyDTO>(typeBExp),
                TypeBLimitOfError typeBLim => context.Mapper.Map<TypeBLimitOfErrorDTO>(typeBLim),
                TypeBNormalProbabilityDistribution typeBNorm => context.Mapper.Map<TypeBNormalProbabilityDistributionDTO>(typeBNorm),
                TypeBNormalRelativeLimitOfError typeBNormRel => context.Mapper.Map<TypeBNormalRelativeLimitOfErrorDTO>(typeBNormRel),
                TypeBRectangularProbabilityDistribution typeBRect => context.Mapper.Map<TypeBRectangularProbabilityDistributionDTO >(typeBRect),
                TypeBRectangularRelativeLimitOfError typeBRectRel => context.Mapper.Map<TypeBRectangularRelativeLimitOfErrorDTO>(typeBRectRel),
                TypeBTriangularProbabilityDistribution typeBTri => context.Mapper.Map<TypeBTriangularProbabilityDistributionDTO>(typeBTri),
                TypeBTriangularRelativeLimitOfError typeBTriRel => context.Mapper.Map<TypeBTriangularRelativeLimitOfErrorDTO>(typeBTriRel),
                TypeBStandardUncertainty typeBStd => context.Mapper.Map<TypeBStandardUncertaintyDTO>(typeBStd),
                _ => throw new Exception("Unknown Input Parameter Type")
            };

        }

    }
}
