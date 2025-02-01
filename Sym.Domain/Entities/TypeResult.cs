using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Domain.Entities
{
    public class TypeResult : TypeParameterBase
    {
        public DistributionBase Distribution { get; set; } =new DistributionAutomatic();
        public TypeResultCapabilityProof CapabilityProof { get; set; } = new TypeResultCapabilityProof();
        public TypeResultComplianceAssessment ComplianceAssessment { get; set; } = new TypeResultComplianceAssessment();


        public double DoF { get; set; }
        public double Value { get; set; }
        public double StandardUncertainty { get; set; }
        public double ExpandedUncertainty { get; set; }
        public DistributionBase ResultDistribution { get; set; } = new DistributionNormal();


    }
}
