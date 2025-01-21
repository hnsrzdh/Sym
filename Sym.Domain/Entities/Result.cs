using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Domain.Entities
{
    public class Result
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<ResultData> Data { get; set; }

        public string ModelName { get; set; }
    }
}
