using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Sym.Domain.Entities
{
    public class Formula
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }

        public string ModelName {  get; set; }




    }
}
