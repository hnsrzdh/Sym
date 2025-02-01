using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Domain.Entities
{
    public class DistributionTrapezoidal : DistributionBase
    {
        public double ShapeFactor { get; set; }
        public DistributionTrapezoidal()
        {
            CoverageFactor = 1.79;
            ShapeFactor = 0.5;
        }
    }
}
