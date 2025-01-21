using Sym.Core.Interfaces;
using Sym.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Core.UseCases
{
    public class ModelUseCase:IModelUseCase
    {
        private readonly IModelRepository _modelRepository;

        public ModelUseCase(IModelRepository modelRepository)
        {
            _modelRepository = modelRepository;
        }

        public async Task<Model> GetModelByNameAsync(string name)
        {
            return await _modelRepository.GetModelByIdAsync(name);
        }

        public async Task AddModelAsync(Model model)
        {
            await _modelRepository.AddModelAsync(model);
        }

        public async Task UpdateModelAsync(Model model)
        {
            await _modelRepository.UpdateModelAsync(model);
        }

        public async Task DeleteModelAsync(string name)
        {
            await _modelRepository.DeleteModelAsync(name);
        }
    }
}
