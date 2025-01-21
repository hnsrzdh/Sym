using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Infrastructure.Persistence.Entities
{
    public class ParameterDataEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Value { get; set; }
        public string Unit { get; set; }


        public int ParameterId { get; set; }
        public ParameterEntity Parameter { get; set; }
    }
    public class ParameterDataConfiguration : IEntityTypeConfiguration<ParameterDataEntity>
    {
        public void Configure(EntityTypeBuilder<ParameterDataEntity> builder)
        {
            builder.ToTable("ParametersData");
            builder.HasKey(x => x.Id);
            builder.Property(e => e.Id).ValueGeneratedOnAdd();
            builder.Property(p => p.Name).HasMaxLength(100);
            builder.Property(p => p.Unit).HasMaxLength(100);
            builder.HasOne(p => p.Parameter).WithMany(s => s.Data);
        }
    }
}
