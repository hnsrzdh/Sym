using Sym.Domain.DTOs;
using Sym.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Core.Interfaces
{
    public interface IModelMapper
    {
        Model MapToDomain(object entity);

        object MapToEntity(Model model);
        object MapToEntity(Model model, object existingEntity);

        ModelDTO MapToDTO(Model domainModel);
        Model MapToDomain(ModelDTO dto);
        ModelDTO MapToDTO(Model model, ModelDTO existingDTO);
    }
}
