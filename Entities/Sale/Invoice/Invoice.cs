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
        public virtual StateSale State { get; set; }
        public int Invoice_Code { get; set; }
        public virtual User.User User { get; set; }
        public DateTime Date_Dm { get; set; }
        public string Date_Ds { get; set; }
     
        public Branch.Branch Branch { get; set; }
        public virtual ICollection<Product.Product> Products { get; set; }
        public virtual PreInvoice.PreInvoice PreInvoice { get; set; }
        public int PreInvoice_Id { get; set; }

        public Guid UniqeCode { get; set; }
    }
    public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            builder.Property(t => t.Invoice_Code)
                    .IsRequired();
            builder.HasOne(t => t.PreInvoice).WithOne(z=>z.Invoice).HasForeignKey<PreInvoice.PreInvoice>(z=>z.Invoice_Id);
        }
    }
}
