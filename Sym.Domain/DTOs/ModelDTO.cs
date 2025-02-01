using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Domain.DTOs
{
    public class ModelDTO
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public List<FormulaDTO> Formules { get; set; } = new List<FormulaDTO>();
        public List<RegressionDTO> Regressions { get; set; } = new List<RegressionDTO>();

    }
}
