using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Domain.Entities
{
    public class Model
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public List<Formula> Formules { get; set; } = new List<Formula>();
        public List<Regression> Regressions { get; set; } = new List<Regression>();

    }
}
