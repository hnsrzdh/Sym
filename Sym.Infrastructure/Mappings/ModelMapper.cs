using Sym.Core.Interfaces;
using Sym.Domain.DTOs;
using Sym.Domain.Entities;
using Sym.Infrastructure.Data;
using Sym.Infrastructure.Persistence.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using Parameter = Sym.Domain.Entities.Parameter;

namespace Sym.Infrastructure.Mappings
{
    public class ModelMapper : IModelMapper
    {
        public Model MapToDomain(object entity)
        {
            var modelEntity = entity as ModelEntity;
            if (modelEntity == null) 
                throw new ArgumentException("Invalid entity type");

            var model = new Model
            {
                Name = modelEntity.Name,
                Description = modelEntity.Description,
                Parameters = new List<Parameter>(),
                Results = new List<Result>(),
                Formules = new List<Formula>(),
            };
            foreach (var item in modelEntity.Results)
            {
                model.Results.Add(MapToDomain(item));
            }
            foreach (var item in modelEntity.Parameters)
            {
                model.Parameters.Add(MapToDomain(item));
            }
            foreach (var item in modelEntity.Formules)
            {
                model.Formules.Add(MapToDomain(item));
            }

            return model;
        }
        public object MapToEntity(Model model)
        {
            var entity = new ModelEntity();
            return MapToEntity(model, entity);
        }
        public object MapToEntity(Model model, object existingEntity)
        {
            var entity = existingEntity as ModelEntity;
            if (entity == null)
                throw new ArgumentException("Invalid entity type");

            entity.Name = model.Name;
            entity.Description = model.Description;
            entity.Parameters = new List<ParameterEntity>();
            entity.Results = new List<ResultEntity>();
            entity.Formules = new List<FormulaEntity>();

            foreach (var item in model.Results)
            {
                entity.Results.Add(MapToEntity(item));
            }
            foreach (var item in model.Parameters)
            {
                entity.Parameters.Add(MapToEntity(item));
            }
            foreach (var item in model.Formules)
            {
                entity.Formules.Add(MapToEntity(item));
            }

            return entity;
        }
        public Model MapToDomain(ModelDTO dto)
        {
            var model = new Model
            {
                Name = dto.Name,
                Description = dto.Description,
                Parameters = new List<Parameter>(),
                Results = new List<Result>(),
                Formules = new List<Formula>(),
            };
            foreach (var item in dto.Results)
            {
                model.Results.Add(MapToDomain(item));
            }
            foreach (var item in dto.Parameters)
            {
                model.Parameters.Add(MapToDomain(item));
            }
            foreach (var item in dto.Formules)
            {
                model.Formules.Add(MapToDomain(item));
            }

            return model;
        }
        public ModelDTO MapToDTO(Model model)
        {
            var dto = new ModelDTO();
            return MapToDTO(model, dto);
        }
        public ModelDTO MapToDTO(Model model, ModelDTO existingDTO)
        {
            existingDTO.Name = model.Name;
            existingDTO.Description = model.Description;
            existingDTO.Parameters = new List<ParameterDTO>();
            existingDTO.Results = new List<ResultDTO>();
            existingDTO.Formules = new List<FormulaDTO>();

            foreach (var item in model.Results)
            {
                existingDTO.Results.Add(MapToDTO(item));
            }
            foreach (var item in model.Parameters)
            {
                existingDTO.Parameters.Add(MapToDTO(item));
            }
            foreach (var item in model.Formules)
            {
                existingDTO.Formules.Add(MapToDTO(item));
            }

            return existingDTO;
        }


        private Formula MapToDomain(FormulaEntity entity)
        {
            return new Formula
            {
                Id = entity.Id,
                Name = entity.Name,
                Value = entity.Value,
                ModelName = entity.ModelName
            };
        }
        private FormulaEntity MapToEntity(Formula formula)
        {
            return new FormulaEntity
            {
                Id = formula.Id,
                Name = formula.Name,
                Value = formula.Value,
                ModelName = formula.ModelName
            };
        }
        private ResultData MapToDomain(ResultDataEntity entity)
        {
            return new ResultData
            {
                Id = entity.Id,
                Quantity = entity.Quantity,
                Name = entity.Name,
                Unit = entity.Unit,
                Value = Utilities.GetVauleByType(entity.Value, entity.Type),
                ResultId = entity.ResultId,
            };
        }
        private ResultDataEntity MapToEntity(ResultData resultData)
        {
            return new ResultDataEntity
            {
                Id = resultData.Id,
                Quantity = resultData.Quantity,
                Name = resultData.Name,
                Value = resultData.Value.ToString(),
                Unit = resultData.Unit,
                ResultId = resultData.ResultId,
                Type = Utilities.GetVauleType(resultData.Value)
            };
        }
        private ParameterData MapToDomain(ParameterDataEntity entity)
        {
            return new ParameterData
            {
                Id = entity.Id,
                Name = entity.Name,
                Unit = entity.Unit,
                Value = Utilities.GetVauleByType(entity.Value, entity.Type),
                ParameterId = entity.ParameterId,
            };
        }
        private ParameterDataEntity MapToEntity(ParameterData parameterData)
        {
            return new ParameterDataEntity
            {
                Id = parameterData.Id,
                Name = parameterData.Name,
                Value = parameterData.Value.ToString(),
                Unit = parameterData.Unit,
                ParameterId = parameterData.ParameterId,
                Type = Utilities.GetVauleType(parameterData.Value)
            };
        }
        private Result MapToDomain(ResultEntity entity)
        {
            var result = new Result
            {
                Id = entity.Id,
                Name = entity.Name,
                Data = new List<Domain.Entities.ResultData>(),
                ModelName = entity.ModelName
            };
            foreach (var item in entity.Data)
            {
                result.Data.Add(MapToDomain(item));
            }

            return result;
        }
        private ResultEntity MapToEntity(Result result)
        {
            var entity = new ResultEntity
            {
                Name = result.Name,
                Data = new List<ResultDataEntity>(),
                ModelName = result.ModelName
            };
            if (result.Id >= 0)
                entity.Id = result.Id;
            foreach (var item in result.Data)
            {
                entity.Data.Add(MapToEntity(item));
            }

            return entity;
        }
        private Parameter MapToDomain(ParameterEntity entity)
        {
            var result = new Parameter
            {
                Id = entity.Id,
                Name = entity.Name,
                Data = new List<Domain.Entities.ParameterData>(),
                ModelName = entity.ModelName
            };
            foreach (var item in entity.Data)
            {
                result.Data.Add(MapToDomain(item));
            }

            return result;
        }
        private ParameterEntity MapToEntity(Parameter parameter)
        {
            var entity = new ParameterEntity
            {
                Name = parameter.Name,
                Data = new List<ParameterDataEntity>(),
                ModelName = parameter.ModelName
            };
            if(parameter.Id>=0)
                entity.Id = parameter.Id;
            foreach (var item in parameter.Data)
            {
                entity.Data.Add(MapToEntity(item));
            }

            return entity;
        }

        private Formula MapToDomain(FormulaDTO dto)
        {
            return new Formula
            {
                Id = dto.Id,
                Name = dto.Name,
                Value = dto.Value,
                ModelName = dto.ModelName
            };
        }
        private FormulaDTO MapToDTO(Formula formula)
        {
            return new FormulaDTO
            {
                Id = formula.Id,
                Name = formula.Name,
                Value = formula.Value,
                ModelName = formula.ModelName
            };
        }
        private ResultData MapToDomain(ResultDataDTO dto)
        {
            return new ResultData
            {
                Id = dto.Id,
                Quantity = dto.Quantity,
                Name = dto.Name,
                Unit = dto.Unit,
                Value = Utilities.GetVauleByType(dto.Value, dto.Type),
                ResultId = dto.ResultId,
            };
        }
        private ResultDataDTO MapToDTO(ResultData resultData)
        {
            return new ResultDataDTO
            {
                Id = resultData.Id,
                Quantity = resultData.Quantity,
                Name = resultData.Name,
                Value = resultData.Value.ToString(),
                Unit = resultData.Unit,
                ResultId = resultData.ResultId,
                Type = Utilities.GetVauleType(resultData.Value)
            };
        }
        private ParameterData MapToDomain(ParameterDataDTO dto)
        {
            return new ParameterData
            {
                Id = dto.Id,
                Name = dto.Name,
                Unit = dto.Unit,
                Value = Utilities.GetVauleByType(dto.Value, dto.Type),
                ParameterId = dto.ParameterId,
            };
        }
        private ParameterDataDTO MapToDTO(ParameterData parameterData)
        {
            return new ParameterDataDTO
            {
                Id = parameterData.Id,
                Name = parameterData.Name,
                Value = parameterData.Value.ToString(),
                Unit = parameterData.Unit,
                ParameterId = parameterData.ParameterId,
                Type = Utilities.GetVauleType(parameterData.Value)
            };
        }
        private Result MapToDomain(ResultDTO dto)
        {
            var result = new Result
            {
                Id = dto.Id,
                Name = dto.Name,
                Data = new List<ResultData>(),
                ModelName = dto.ModelName
            };
            foreach (var item in dto.Data)
            {
                result.Data.Add(MapToDomain(item));
            }

            return result;
        }
        private ResultDTO MapToDTO(Result result)
        {
            var dto = new ResultDTO
            {
                Id = result.Id,
                Name = result.Name,
                Data = new List<ResultDataDTO>(),
                ModelName = result.ModelName
            };
            foreach (var item in result.Data)
            {
                dto.Data.Add(MapToDTO(item));
            }

            return dto;
        }
        private Parameter MapToDomain(ParameterDTO dto)
        {
            var result = new Parameter
            {
                Id = dto.Id,
                Name = dto.Name,
                Data = new List<ParameterData>(),
                ModelName = dto.ModelName
            };
            foreach (var item in dto.Data)
            {
                result.Data.Add(MapToDomain(item));
            }

            return result;
        }
        private ParameterDTO MapToDTO(Parameter parameter)
        {
            var dto = new ParameterDTO
            {
                Id = parameter.Id,
                Name = parameter.Name,
                Data = new List<ParameterDataDTO>(),
                ModelName = parameter.ModelName
            };
            foreach (var item in parameter.Data)
            {
                dto.Data.Add(MapToDTO(item));
            }

            return dto;
        }
    }
}
