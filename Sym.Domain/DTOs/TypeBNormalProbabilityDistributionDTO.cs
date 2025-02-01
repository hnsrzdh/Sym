using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Domain.DTOs
{
    public class TypeBNormalProbabilityDistributionDTO : TypeInputParameterDTO
    {
        public override DistributionBaseDTO Distribution { get; set; } = new DistributionNormalDTO();

        public TypeBNormalProbabilityDistributionDTO()
        {
        }
    }

}
