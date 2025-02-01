using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Domain.Entities
{
    public class TypeBExpandedUncertainty:TypeInputParameter
    {
        public override DistributionBase Distribution { get; set; } = new DistributionNormal();
        public double ExpandedUncertainty { get; set; }

        public double CoverageFactor {  get; set; }

        public TypeBExpandedUncertainty()
        {

        }
      }
}
