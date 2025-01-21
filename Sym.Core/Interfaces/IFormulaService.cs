using Sym.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Core.Interfaces
{
    public interface IFormulaService
    {
        Task<List<FormulaParameter>> ExtractParameters(Model model, Formula formula);
        Task<bool> IsParametersExist(List<FormulaParameter> formula, List<Parameter> calculatedParameters);
    }
}
