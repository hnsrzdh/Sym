using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sym.Infrastructure.Persistence.Entities
{
    public class ResultDataEntity
    {
        public int Id {  get; set; }
        public string Quantity { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Value { get; set; }
        public string Unit { get; set; }

        public int ResultId { get; set; }
        public ResultEntity Result { get; set; }
    }
    public class ResultDataConfiguration : IEntityTypeConfiguration<ResultDataEntity>
    {
        public void Configure(EntityTypeBuilder<ResultDataEntity> builder)
        {
            builder.ToTable("ResultsData");
            builder.HasKey(x => x.Id);
            builder.Property(e => e.Id).ValueGeneratedOnAdd();
            builder.Property(p => p.Quantity).HasMaxLength(100);
            builder.Property(p => p.Name).HasMaxLength(100);
            builder.Property(p => p.Unit).HasMaxLength(100);
            builder.HasOne(p => p.Result).WithMany(s => s.Data);
        }
    }

}
