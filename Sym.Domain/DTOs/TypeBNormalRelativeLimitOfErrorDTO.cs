using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Domain.DTOs
{
    public class TypeBNormalRelativeLimitOfErrorDTO : TypeInputParameterDTO
    {
        public override DistributionBaseDTO Distribution { get; set; } = new DistributionNormalDTO();
        public double RelativeStandardUncertainty { get; set; }
        public double MinimumStandardUncertainty { get; set; }

        public TypeBNormalRelativeLimitOfErrorDTO()
        {
        }
    }

}
