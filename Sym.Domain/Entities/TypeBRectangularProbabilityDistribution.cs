using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Domain.Entities
{
    public class TypeBRectangularProbabilityDistribution : TypeInputParameter
    {
        public override DistributionBase Distribution { get; set; } = new DistributionRectangular();
        public double HalfWidthOfLimit { get; set; }
        public double RelativeErrorOfUncertainty { get; set; }

        public TypeBRectangularProbabilityDistribution()
        {
        }
    }

}
