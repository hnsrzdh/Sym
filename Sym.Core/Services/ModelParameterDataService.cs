using Sym.Core.Interfaces;
using Sym.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Core.Services
{
    public class ModelParameterDataService : IModelParameterDataService
    {
        private readonly IModelRepository _modelRepository;

        public ModelParameterDataService(IModelRepository modelRepository)
        {
            _modelRepository = modelRepository;
        }

        public async Task<ModelParameterData> GetDataByIdAsync(string id)
        {
            return await Task.FromResult(new ModelParameterData());
        }

        public async Task<IEnumerable<ModelParameterData>> GetAllDataAsync()
        {
            return await Task.FromResult(new List<ModelParameterData>());
        }

        public async Task AddDataAsync(ModelParameterData data)
        {
        }
    }
}
