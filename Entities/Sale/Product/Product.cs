using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Source.Entities.Sale.Product
{
    //اقلام درون فاکتور . پیش فاکتور
    public class Product : BaseEntity
    {
        public virtual ProductBase ProductBase { get; set; }
        public int Product_QTY { get; set; }
        public virtual StateProduct Product_State { get; set; }
        public decimal Product_Price { get; set; }
    }
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(t => t.Product_QTY)
                    .IsRequired();
        }
    }
}
