using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Domain.Entities
{
    public class TypeResultCapabilityProof
    {
        public bool Enabled { get; set; } 
        public double Tolerance { get; set; }   
        public double Limit { get; set; }
        public double Index {  get; set; }
        public bool Acceptance { get; set; } = false;
    }
}
