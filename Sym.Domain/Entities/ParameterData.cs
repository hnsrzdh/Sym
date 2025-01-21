using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Domain.Entities
{
    public class ParameterData
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public dynamic Value { get; set; }
        public string Unit { get; set; }

        public int ParameterId {  get; set; }

        public override string ToString() 
        {
            return $"{Name}: {Value} {Unit}";
        }
    }
}
