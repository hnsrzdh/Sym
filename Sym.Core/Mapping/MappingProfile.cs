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
    public class MappingProfile:AutoMapper.Profile
    {
        public MappingProfile()
        {
            // Normal mappings
            CreateMap<ModelDTO, Model>();
            CreateMap<FormulaDTO, Formula>();
            CreateMap<RegressionDTO, Regression>();
            CreateMap<Model, ModelDTO>();
            CreateMap<Formula, FormulaDTO>();
            CreateMap<Regression, RegressionDTO>();
            CreateMap<MonteCarloSimulation, MonteCarloSimulationDTO>();
            CreateMap<MonteCarloSimulationDTO, MonteCarloSimulation>();

            CreateMap<TypeResultDTO, TypeResult>();
            CreateMap<TypeResult, TypeResultDTO>();
            CreateMap<TypeResultCapabilityProofDTO, TypeResultCapabilityProof>();
            CreateMap<TypeResultCapabilityProof, TypeResultCapabilityProofDTO>();
            CreateMap<TypeResultComplianceAssessmentDTO, TypeResultComplianceAssessment>();
            CreateMap<TypeResultComplianceAssessment, TypeResultComplianceAssessmentDTO>();

            CreateMap<DistributionBaseDTO, DistributionBase>().ConvertUsing<DistributionConverter>();
            CreateMap<DistributionBase, DistributionBaseDTO>().ConvertUsing<DistributionDTOConverter>();
            CreateMap<DistributionAutomaticDTO, DistributionAutomatic>();
            CreateMap<DistributionNormalDTO, DistributionNormal>();
            CreateMap<DistributionRectangularDTO, DistributionRectangular>();
            CreateMap<DistributionTrapezoidalDTO, DistributionTrapezoidal>();
            CreateMap<DistributionTriangularDTO, DistributionTriangular>();
            CreateMap<DistributionAutomatic, DistributionAutomaticDTO>();
            CreateMap<DistributionNormal, DistributionNormalDTO>();
            CreateMap<DistributionRectangular, DistributionRectangularDTO>();
            CreateMap<DistributionTrapezoidal, DistributionTrapezoidalDTO>();
            CreateMap<DistributionTriangular, DistributionTriangularDTO>();

            CreateMap<TypeInputParameterDTO, TypeInputParameter>().ConvertUsing<InputParameterConverter>();
            CreateMap<TypeInputParameter, TypeInputParameterDTO>().ConvertUsing<InputParameterDTOConverter>();
            CreateMap<TypeADTO, TypeA>();
            CreateMap<TypeBExpandedUncertaintyDTO, TypeBExpandedUncertainty>();
            CreateMap<TypeBLimitOfErrorDTO, TypeBLimitOfError>();
            CreateMap<TypeBNormalProbabilityDistributionDTO, TypeBNormalProbabilityDistribution>();
            CreateMap<TypeBNormalRelativeLimitOfErrorDTO, TypeBNormalRelativeLimitOfError>();
            CreateMap<TypeBRectangularProbabilityDistributionDTO, TypeBRectangularProbabilityDistribution>();
            CreateMap<TypeBRectangularRelativeLimitOfErrorDTO, TypeBRectangularRelativeLimitOfError>();
            CreateMap<TypeBTriangularProbabilityDistributionDTO, TypeBTriangularProbabilityDistribution>();
            CreateMap<TypeBTriangularRelativeLimitOfErrorDTO, TypeBTriangularRelativeLimitOfError>();
            CreateMap<TypeBStandardUncertaintyDTO, TypeBStandardUncertainty>();
            CreateMap<TypeA, TypeADTO>();
            CreateMap<TypeBExpandedUncertainty, TypeBExpandedUncertaintyDTO>();
            CreateMap<TypeBLimitOfError, TypeBLimitOfErrorDTO>();
            CreateMap<TypeBNormalProbabilityDistribution, TypeBNormalProbabilityDistributionDTO>();
            CreateMap<TypeBNormalRelativeLimitOfError, TypeBNormalRelativeLimitOfErrorDTO>();
            CreateMap<TypeBRectangularProbabilityDistribution, TypeBRectangularProbabilityDistributionDTO>();
            CreateMap<TypeBRectangularRelativeLimitOfError, TypeBRectangularRelativeLimitOfErrorDTO>();
            CreateMap<TypeBTriangularProbabilityDistribution, TypeBTriangularProbabilityDistributionDTO>();
            CreateMap<TypeBTriangularRelativeLimitOfError, TypeBTriangularRelativeLimitOfErrorDTO>();
            CreateMap<TypeBStandardUncertainty, TypeBStandardUncertaintyDTO>();
        }
    }
}
