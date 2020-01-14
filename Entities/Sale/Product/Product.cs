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
        public int Product_QTY { get; set; }
        public decimal Product_Price { get; set; }
        public int ProductBase_Id { get; set; }
        public virtual ProductBase ProductBase { get; set; }
        public int Product_State_Id { get; set; }
        public virtual StateProduct Product_State { get; set; }
        public int PreinvoiceId { get; set; }
        public PreInvoice.PreInvoice PreInvoice { get; set; }
        public int InvoiceId { get; set; }
        public Invoice.Invoice Invoice { get; set; }

    }
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(t => t.Product_QTY)
                    .IsRequired();

            builder.HasOne(z => z.Invoice).WithMany(z => z.Products).HasForeignKey(z => z.InvoiceId);
            builder.HasOne(z => z.PreInvoice).WithMany(z => z.Products).HasForeignKey(z => z.PreinvoiceId);
            builder.HasOne(z => z.Product_State).WithMany(z => z.Products).HasForeignKey(z => z.Product_State_Id);
            builder.HasOne(z => z.ProductBase).WithMany(z => z.Products).HasForeignKey(z => z.ProductBase_Id);

        }
    }
}
