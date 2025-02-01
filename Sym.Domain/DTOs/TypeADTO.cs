using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Domain.DTOs
{
    public class TypeADTO:TypeInputParameterDTO
    {
        public List<double> Observations { get; set; } = new List<double>();
        public override DistributionBaseDTO Distribution { get; set; } = new DistributionNormalDTO();
        public string UncertaintyEvaluation { get; set; } = "Experimental";
        public double StandardDeviation { get; set; }

        public TypeADTO()
        {
        }
    }
}
