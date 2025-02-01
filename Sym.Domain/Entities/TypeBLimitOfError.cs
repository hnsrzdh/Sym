using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Domain.Entities
{
    public class TypeBLimitOfError : TypeInputParameter
    {
        public override DistributionBase Distribution { get; set; } = new DistributionRectangular();
        public double LimitOfError { get; set; }

        public TypeBLimitOfError()
        {
        }
    }
 
}
