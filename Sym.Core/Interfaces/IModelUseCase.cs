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
        Task<Model> CalculateGUF(Model model);
        Task<Model> CalculateRegression(Model model);
    }
}
