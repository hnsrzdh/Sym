using Sym.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Core.Interfaces
{
    public interface IModelParameterService
    {
        Task<ModelParameter> GetParameterByIdAsync(string id);
        Task<IEnumerable<ModelParameter>> GetAllParametersAsync();
        Task AddParameterAsync(ModelParameter parameter);
    }
}
