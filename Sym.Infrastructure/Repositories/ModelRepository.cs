using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Sym.Core.Interfaces;
using Sym.Domain.Entities;

namespace Sym.Infrastructure.Repositories
{
    public class ModelRepository : IModelRepository
    {
        public Task AddModelAsync(Model model)
        {
            throw new NotImplementedException();
        }

        public Task DeleteModelAsync(string id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Model>> GetAllModelsAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Model> GetModelByIdAsync(string id)
        {
            throw new NotImplementedException();
        }

        public Task UpdateModelAsync(Model model)
        {
            throw new NotImplementedException();
        }
    }
}
