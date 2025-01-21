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
        public List<Parameter> Parameters { get; set; }
        public List<Formula> Formules { get; set; }
        public List<Result> Results { get; set; }


    }
}
