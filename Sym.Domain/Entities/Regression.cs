using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Domain.Entities
{
    public class Regression
    {
        public List<string> Quantities { get; set; } = new List<string>();
        public List<string> ExpandedUncertainies { get; set; } = new List<string>();
        public double Slope { get; set; }
        public double Intercept { get; set; }

        public override string ToString()
        {
            return $"Y={Slope}X+{Intercept}";
        }
    }
}
