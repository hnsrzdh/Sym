using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Domain.Entities
{
    public abstract class TypeInputParameter:TypeParameterBase
    {
        public double DoF { get; set; }
        public double Value { get; set; }
        public double StandardUncertainty { get; set; }
        public double SensitivityCoeff { get; set; }
        public double UncertaintyContribution { get; set; }
        public double RelativeContribution { get; set; }
        public abstract DistributionBase Distribution { get; set; }
    }
}
