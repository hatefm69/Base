using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Source.Entities.Sale.BaseSale;
using System;
using System.Collections.Generic;
using System.Text;

namespace Source.Entities.Sale.Invoice
{
    //فاکتور
    public class Invoice : BaseEntity
    {

        public string Invoice_Code { get; set; }
        public DateTime Date_Dm { get; set; }
        public string Date_Ds { get; set; }
        public Guid UniqeCode { get; set; }
        public int? Branch_Id { get; set; }
        public Branch.Branch Branch { get; set; }
        public int? UserMechanic_Id { get; set; }
        public virtual User.User UserMechanic { get; set; }
        //public int? UserCustomer_Id { get; set; }
        //public virtual User.User UserCustomer { get; set; }
        public int? State_Id { get; set; }

        public virtual StateSale State { get; set; }
        public int? PreInvoice_Id { get; set; }

        public virtual PreInvoice.PreInvoice PreInvoice { get; set; }
        public virtual ICollection<Product.Product> Products { get; set; }
    }
    public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            builder.Property(t => t.Invoice_Code)
                    .IsRequired();

            builder.HasOne(z => z.State).WithMany(z => z.Invoices).HasForeignKey(z=>z.State_Id);
            builder.HasOne(z => z.UserMechanic).WithMany(z => z.Invoices).HasForeignKey(z => z.UserMechanic_Id);
           // builder.HasOne(z => z.UserCustomer).WithMany(z => z.Invoices).HasForeignKey(z => z.UserCustomer_Id);
            builder.HasOne(z => z.Branch).WithMany(z => z.Invoices).HasForeignKey(z => z.Branch_Id);
            builder.HasOne(z => z.PreInvoice).WithOne(z => z.Invoice).HasForeignKey<PreInvoice.PreInvoice>(z => z.Invoice_Id);
            builder.HasMany(z => z.Products).WithOne(z => z.Invoice).HasForeignKey(z => z.Invoice_Id);
        }
    }
}
