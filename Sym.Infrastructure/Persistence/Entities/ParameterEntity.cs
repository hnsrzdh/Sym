using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Infrastructure.Persistence.Entities
{
    public class ParameterEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<ParameterDataEntity> Data { get; set; }

        public string ModelName { get; set; }
        public ModelEntity Model { get; set; }
    }
    public class ParameterConfiguration : IEntityTypeConfiguration<ParameterEntity>
    {
        public void Configure(EntityTypeBuilder<ParameterEntity> builder)
        {
            builder.ToTable("Parameters");
            builder.HasKey(x => x.Id);
            builder.Property(e => e.Id).ValueGeneratedOnAdd();
            builder.Property(p => p.Name).HasMaxLength(100);
            builder.HasOne(p => p.Model).WithMany(s => s.Parameters);
        }
    }
}
