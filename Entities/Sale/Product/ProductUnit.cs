using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Source.Entities.Sale.Product
{
    //واحد کالا
    public class ProductUnit : BaseEntity
    {
        public string Value { get; set; }
        public virtual ICollection<ProductBase> ProductBases { get; set; }
    }
    public class ProductUnitConfiguration : IEntityTypeConfiguration<ProductUnit>
    {
        public void Configure(EntityTypeBuilder<ProductUnit> builder)
        {
            builder.Property(t => t.Value)
        .IsRequired();

            builder.HasMany<ProductBase>(z => z.ProductBases).WithOne(x => x.Unit).HasForeignKey(s => s.Unit_Id);
        }
    }
}
