using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Source.Entities.Sale.BaseSale;
using System;
using System.Collections.Generic;
using System.Text;

namespace Source.Entities.Sale.PreInvoice
{
    //پیش فاکتور
    public class PreInvoice : BaseEntity
    {
        public virtual StateSale State { get; set; }
        public int Invoice_Code { get; set; }
        public virtual User.User User { get; set; }
        public DateTime Date_Dm { get; set; }
        public string Date_Ds { get; set; }
        public virtual Branch.Branch Branch { get; set; }
        public IEnumerable<Product.Product> Product { get; set; }
        public virtual Invoice.Invoice Invoice{ get; set; }
        public int Invoice_Id{ get; set; }
    }
    public class PreInvoiceConfiguration : IEntityTypeConfiguration<PreInvoice>
    {
        public void Configure(EntityTypeBuilder<PreInvoice> builder)
        {
            builder.Property(t => t.Invoice_Code)
                    .IsRequired();
        }
    }
}
