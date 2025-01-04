using Sym.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Core.Interfaces
{
    public interface IModelUseCase
{
        Task<IEnumerable<Model>> GetAllModelsAsync();
        Task AddModelAsync(Model model);
        Task UpdateModelAsync(Model model);
        Task DeleteModelAsync(string id);
    }
}
