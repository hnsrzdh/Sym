using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Domain.Entities
{
    public class TypeBTriangularProbabilityDistribution : TypeInputParameter
    {
        public override DistributionBase Distribution { get; set; } = new DistributionTriangular();
        public double HalfWidthOfLimit { get; set; }
        public double RelativeErrorOfUncertainty { get; set; }

        public TypeBTriangularProbabilityDistribution()
        {
        }
    }

}
