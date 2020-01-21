using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Source.Entities.Sale.Product
{
    //تعریف فاکتور
    public class ProductBase:BaseEntity
    {
        public string  Product_Name{ get; set; }
        public string Product_Code { get; set; }
        public virtual int Unit_Id { get; set; }
        public virtual ProductUnit Unit { get; set; }
        public ICollection<Product> Products { get; set; }
        public Commission.Commission Commission { get; set; }
        public int? Commission_Id { get; set; }
    }
    public class ProductBaseConfiguration : IEntityTypeConfiguration<ProductBase>
    {
        public void Configure(EntityTypeBuilder<ProductBase> builder)
        {
            builder.Property(t => t.Product_Code)
                    .IsRequired();
            builder.Property(t => t.Product_Name)
                .IsRequired();
            builder.HasOne<ProductUnit>(z => z.Unit).WithMany(x => x.ProductBases).HasForeignKey(s => s.Unit_Id);
            builder.HasOne(x => x.Commission).WithOne(z => z.Product).HasForeignKey<ProductBase>(c => c.Commission_Id);

            builder.HasMany<Product>(z => z.Products).WithOne(z => z.ProductBase).HasForeignKey(z => z.ProductBase_Id);
        }
    }
}
