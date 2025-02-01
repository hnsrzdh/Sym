using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Domain.Entities
{
    public class TypeA:TypeInputParameter
    {
        public List<double> Observations { get; set; } = new List<double>();
        public override DistributionBase Distribution { get; set; } = new DistributionNormal();
        public TypeAUncertaintyEvaluations UncertaintyEvaluation { get; set; } = TypeAUncertaintyEvaluations.Experimental;
        public double StandardDeviation { get; set; }

        public TypeA()
        {
        }
    }
}
