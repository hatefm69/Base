using Entities.Sale;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.BS
{
    public class ProductBase:BaseEntity
    {
        public string Code { get; set; }
        public string Value { get; set; }
        public Unit Unit { get; set; }
        public int Unit_Id { get; set; }
        public IEnumerable<InvoiceD>    InvoiceDs{ get; set; }
    }
    public class ProductBaseConfiguration : IEntityTypeConfiguration<ProductBase>
    {
        public void Configure(EntityTypeBuilder<ProductBase> builder)
        {
            builder.Property(p => p.Value).IsRequired().HasMaxLength(100);
            builder.Property(p => p.Code).IsRequired();
            builder.HasMany(z => z.InvoiceDs).WithOne(z => z.ProductBase).HasForeignKey(z => z.ProductBase_Id);

            builder.HasOne(z => z.Unit).WithMany(z => z.ProductBases).HasForeignKey(z => z.Unit_Id);
        }
    }
}
