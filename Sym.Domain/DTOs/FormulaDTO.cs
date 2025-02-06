using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Sym.Domain.DTOs
{
    public class FormulaDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
        public List<string> SubValues { get; set; } = new List<string>();
        public TypeResultDTO Result { get; set; } = new TypeResultDTO();
        public List<TypeInputParameterDTO> Parameters { get; set; } = new List<TypeInputParameterDTO>();
        public MonteCarloSimulationDTO MonteCarloSimulation { get; set; } = new MonteCarloSimulationDTO { Enabled = false };

    }
}
