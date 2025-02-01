using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Domain.Entities
{
    public class DistributionNormal:DistributionBase
    {
        public DistributionNormal()
        {
            CoverageFactor = 2;
        }
    }
}
