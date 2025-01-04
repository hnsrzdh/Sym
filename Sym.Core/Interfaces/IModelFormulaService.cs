using Sym.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Core.Interfaces
{
    public interface IModelFormulaService
    {
        Task<string> CalculateFormulaAsync(string formula, Dictionary<string, dynamic> parameters);
    }
}
