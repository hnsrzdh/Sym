using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Domain.Entities
{
    public class ResultData
    {
        public int Id {  get; set; }
        public string Quantity { get; set; }
        public string Name { get; set; }
        public dynamic Value { get; set; }
        public string Unit { get; set; }

        public int ResultId {  get; set; }
        public override string ToString()
        {
            return $"{Quantity} - {Name}: {Value} {Unit}";
        }
    }
}
