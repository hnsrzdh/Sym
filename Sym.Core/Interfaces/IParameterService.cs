using Sym.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Core.Interfaces
{
    public interface IParameterService
    {
        Task<Parameter> GetParameterByName(Model model, string name);
        Task<ParameterData> GetParameterData(Parameter parameter, string attribute);
        Task<List<ParameterData>> GetAllParameterData(Parameter parameter, string attribute);
        Task<string> GetDistributionType(Parameter parameter);
        Task<string> GetDOF(Parameter parameter);
        Task<bool> AddStandardUncertainty(Parameter parameter, double value, string unit);
        Task<bool> AddDOF(Parameter parameter, int value);
        Task<bool> AddValue(Parameter parameter, double value, string unit);
    }
}
