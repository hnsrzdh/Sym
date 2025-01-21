using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Infrastructure.Persistence.Entities
{
    public class FormulaEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
        public string ModelName { get; set; }
        public ModelEntity Model { get; set; }
    }
    public class FormulaConfiguration : IEntityTypeConfiguration<FormulaEntity>
    {
        public void Configure(EntityTypeBuilder<FormulaEntity> builder)
        {
            builder.ToTable("Formules");
            builder.HasKey(x => x.Id);
            builder.Property(e => e.Id).ValueGeneratedOnAdd();
            builder.Property(p => p.Name).HasMaxLength(100);
            builder.Property(p => p.Value).HasMaxLength(500);
            builder.HasOne(p => p.Model).WithMany(s => s.Formules);
        }
    }
}
