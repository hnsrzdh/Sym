using Sym.Domain.DTOs;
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
        public List<string> SubValues { get; set; } = new List<string>();
        public TypeResult Result { get; set; } = new TypeResult();
        public List<TypeInputParameter> Parameters { get; set; } = new List<TypeInputParameter>();
        public MonteCarloSimulation MonteCarloSimulation { get; set; } = new MonteCarloSimulation { Enabled = false };

    }
}
