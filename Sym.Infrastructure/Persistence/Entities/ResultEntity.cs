using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Infrastructure.Persistence.Entities
{
    public class ResultEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<ResultDataEntity> Data { get; set; }


        public string ModelName { get; set; }
        public ModelEntity Model { get; set; }
    }
    public class ResultConfiguration : IEntityTypeConfiguration<ResultEntity>
    {
        public void Configure(EntityTypeBuilder<ResultEntity> builder)
        {
            builder.ToTable("Results");
            builder.HasKey(x => x.Id);
            builder.Property(e => e.Id).ValueGeneratedOnAdd();
            builder.Property(p => p.Name).HasMaxLength(100);
            builder.HasOne(p => p.Model).WithMany(s => s.Results);
        }
    }
}
