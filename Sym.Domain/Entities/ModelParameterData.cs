using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Domain.Entities
{
    public class ModelParameterData
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public dynamic Value { get; set; }
    }
}
