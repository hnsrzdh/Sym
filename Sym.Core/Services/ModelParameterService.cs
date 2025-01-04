using Sym.Core.Interfaces;
using Sym.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Core.Services
{
    public class ModelParameterService : IModelParameterService
    {
        private readonly IModelRepository _modelRepository;

        public ModelParameterService(IModelRepository modelRepository)
        {
            _modelRepository = modelRepository;
        }

        public async Task<ModelParameter> GetParameterByIdAsync(string id)
        {
            return await Task.FromResult(new ModelParameter());
        }

        public async Task<IEnumerable<ModelParameter>> GetAllParametersAsync()
        {
            return await Task.FromResult(new List<ModelParameter>());
        }

        public async Task AddParameterAsync(ModelParameter parameter)
        {
        }
    }
}
