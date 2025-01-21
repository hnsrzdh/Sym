using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Sym.Core.Interfaces;
using Sym.Domain.Entities;

using Sym.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Sym.Infrastructure.Persistence.Entities;
using Sym.Infrastructure.Persistence;

namespace Sym.Infrastructure.Repositories
{
    public class ModelRepository : IModelRepository
    {
        private readonly SymDbContext _dbContext;
        private readonly IModelMapper _modelMapper;

        public ModelRepository(SymDbContext dbContext, IModelMapper modelMapper) 
        {
            _dbContext = dbContext;
            _modelMapper = modelMapper;
        }

        public async Task AddModelAsync(Model model)
        {
            var entity =(ModelEntity) _modelMapper.MapToEntity(model);

            _dbContext.Models.Add(entity);
            await _dbContext.SaveChangesAsync();
        }
        public async Task DeleteModelAsync(string name)
        {
            var entity = _dbContext.Models.Where(p=>p.Name == name).FirstOrDefault();
            if (entity == null)
                throw new KeyNotFoundException($"model with 'name={name}' was not found.");

            _dbContext.Models.Remove(entity);
            await _dbContext.SaveChangesAsync();
        }
        public async Task<Model> GetModelByIdAsync(string name)
        {
            var entity = await _dbContext.Models.Where(p => p.Name == name)
                .Include(p1=>p1.Formules)
                .Include(p2=>p2.Parameters).ThenInclude(s2=>s2.Data)
                .Include(p3=>p3.Results).ThenInclude(s3=>s3.Data)
                .SingleOrDefaultAsync();

            if (entity == null)
                throw new KeyNotFoundException($"model with 'name={name}' was not found.");

            var model = _modelMapper.MapToDomain(entity);
            return model;
        }
        public async Task UpdateModelAsync(Model model)
        {
            var entity = await _dbContext.Models.Where(p => p.Name == model.Name)
                .Include(p1 => p1.Formules)
                .Include(p2 => p2.Parameters).ThenInclude(s2 => s2.Data)
                .Include(p3 => p3.Results).ThenInclude(s3 => s3.Data)
                .SingleOrDefaultAsync();

            if (entity == null)
                throw new KeyNotFoundException($"model with 'name={model.Name}' was not found.");

            _modelMapper.MapToEntity(model, entity);
            await _dbContext.SaveChangesAsync();
        }
    }
}
