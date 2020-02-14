using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.BS
{
   public class Unit:BaseEntity
    {
        public string Value { get; set; }
        public IEnumerable<ProductBase> ProductBases { get; set; }
    }
    public class UnitConfiguration : IEntityTypeConfiguration<Unit>
    {
        public void Configure(EntityTypeBuilder<Unit> builder)
        {
            builder.Property(p => p.Value).IsRequired().HasMaxLength(100);
            builder.HasMany(z => z.ProductBases).WithOne(z => z.Unit).HasForeignKey(z => z.Unit_Id);
        }
    }
}
