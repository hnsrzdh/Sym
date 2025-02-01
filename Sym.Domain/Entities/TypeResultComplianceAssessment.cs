using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Domain.Entities
{
    public class TypeResultComplianceAssessment
    {
        public bool Enabled { get; set; }
        public TypeResultDecisionRoles DecisionRole { get; set; } = TypeResultDecisionRoles.SimpleAcceptance_SimpleRejection;
        public bool EnableLowerLimit { get; set; }
        public double LowerLimit { get; set; }
        public bool EnableUpperLimit { get; set; }
        public double UpperLimit { get; set; }
        public double AcceptanceLowerLimit { get; set; }
        public double AcceptanceUpperLimit { get; set; }
        public double RejectionLowerLimit { get; set; }
        public double RejectionUpperLimit { get; set; }
        public double Value { get; set; }
        public double ValueLowerLimit { get; set; }
        public double ValueUpperLimit { get; set; }
        public double InsideProbability { get; set; }
        public double OutsideProbability { get; set; }
        public bool Acceptance { get; set; } = false;

    }
}
