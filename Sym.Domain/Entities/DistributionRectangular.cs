using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Domain.Entities
{
    public class DistributionRectangular:DistributionBase
    {
        public DistributionRectangular()
        {
            CoverageFactor = 1.65;
        }
    }
}
