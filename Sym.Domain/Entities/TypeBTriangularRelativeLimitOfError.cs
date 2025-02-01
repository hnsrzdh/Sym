using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Domain.Entities
{
    public class TypeBTriangularRelativeLimitOfError : TypeInputParameter
    {
        public override DistributionBase Distribution { get; set; } = new DistributionTriangular();
        public double RelativeLimitOfError { get; set; }
        public double MinimumLimitOfError { get; set; }

        public TypeBTriangularRelativeLimitOfError()
        {
        }
    }
}
