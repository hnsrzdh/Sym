using Sym.Core.Interfaces;
using Sym.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Core.Services
{
    public class ModelFormulaService : IModelFormulaService
    {
        public async Task<string> CalculateFormulaAsync(string formula, Dictionary<string, dynamic> parameters)
        {
            return await Task.FromResult("result");
        }
    }
}
