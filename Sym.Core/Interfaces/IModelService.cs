using Sym.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Core.Interfaces
{
    public interface IModelService
    {
        Task<bool> Validate(Model model);
        Task<Model> CalculateGUF(Model model);
        Task<Model> CalculateBudget(Model model);
    }
}
