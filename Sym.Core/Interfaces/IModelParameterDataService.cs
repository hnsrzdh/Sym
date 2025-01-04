using Sym.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Core.Interfaces
{
    public interface IModelParameterDataService
    {
        Task<ModelParameterData> GetDataByIdAsync(string id);
        Task<IEnumerable<ModelParameterData>> GetAllDataAsync();
        Task AddDataAsync(ModelParameterData data);
    }
}
