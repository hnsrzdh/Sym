using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Domain.DTOs
{
    public class DistributionTrapezoidalDTO:DistributionBaseDTO
    {
        public double ShapeFactor { get; set; }
        public DistributionTrapezoidalDTO()
        {
        }
    }
}
