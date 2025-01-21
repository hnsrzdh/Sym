using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Infrastructure.Persistence.Entities
{
    public class ModelEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public ICollection<ParameterEntity> Parameters { get; set; }
        public ICollection<FormulaEntity> Formules { get; set; }
        public ICollection<ResultEntity> Results { get; set; }
    }
    public class ModelConfiguration : IEntityTypeConfiguration<ModelEntity>
    {
        public void Configure(EntityTypeBuilder<ModelEntity> builder)
        {
            builder.ToTable("Models");
            builder.HasKey(x => x.Name);
            builder.Property(p => p.Name).HasMaxLength(100);
            builder.Property(p => p.Description).HasMaxLength(1000);
        }
    }
}
