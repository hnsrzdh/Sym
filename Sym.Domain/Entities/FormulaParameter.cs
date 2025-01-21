using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Domain.Entities
{
    public class FormulaParameter
    {
        public Parameter Parameter { get; set; }
        public double Coefficient { get; set; }
    }
}
