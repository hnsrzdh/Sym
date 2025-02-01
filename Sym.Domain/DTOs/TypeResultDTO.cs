using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Domain.DTOs
{
    public class TypeResultDTO : TypeParameterBaseDTO
    {
        public DistributionBaseDTO Distribution { get; set; } =new DistributionAutomaticDTO();
        public TypeResultCapabilityProofDTO CapabilityProof { get; set; } = new TypeResultCapabilityProofDTO();
        public TypeResultComplianceAssessmentDTO ComplianceAssessment { get; set; } = new TypeResultComplianceAssessmentDTO();


        public double DoF { get; set; }
        public double Value { get; set; }
        public double StandardUncertainty { get; set; }
        public double ExpandedUncertainty { get; set; }
        public DistributionBaseDTO ResultDistribution { get; set; } = new DistributionNormalDTO();


    }
}
