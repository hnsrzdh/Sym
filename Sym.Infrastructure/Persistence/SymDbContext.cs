using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Sym.Infrastructure.Persistence.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Infrastructure.Persistence
{
    public class SymDbContext:DbContext
    {
        public DbSet<ModelEntity> Models { get; set; }
        public DbSet<FormulaEntity> Formules { get; set; }
        public DbSet<ParameterEntity> Parameters { get; set; }
        public DbSet<ParameterDataEntity> ParametersData { get; set; }
        public DbSet<ResultEntity> Results { get; set; }
        public DbSet<ResultDataEntity> ResultsData { get; set; }

        public SymDbContext(DbContextOptions options):base(options) 
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new ModelConfiguration());
            modelBuilder.ApplyConfiguration(new FormulaConfiguration());
            modelBuilder.ApplyConfiguration(new ParameterConfiguration());
            modelBuilder.ApplyConfiguration(new ParameterDataConfiguration());
            modelBuilder.ApplyConfiguration(new ResultConfiguration());
            modelBuilder.ApplyConfiguration(new ResultDataConfiguration());

            base.OnModelCreating(modelBuilder);
        }
    }
}
