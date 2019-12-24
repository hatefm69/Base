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
        public virtual ProductUnit Unit { get; set; }
    }
    public class ProductBaseConfiguration : IEntityTypeConfiguration<ProductBase>
    {
        public void Configure(EntityTypeBuilder<ProductBase> builder)
        {
            builder.Property(t => t.Product_Code)
                    .IsRequired();
            builder.Property(t => t.Product_Name)
                .IsRequired();
        }
    }
}
