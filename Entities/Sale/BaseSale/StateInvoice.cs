using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Source.Entities.Sale.BaseSale
{
    //وضعیت فاکتور  و پیش فاکتور
    public class StateSale : BaseEntity
    {
        //Seen,
        //NotSeen
        public string Value { get; set; }
        public virtual ICollection<Source.Entities.Sale.Invoice.Invoice> Invoices { get; set; }
        public virtual ICollection<Source.Entities.Sale.PreInvoice.PreInvoice> PreInvoices { get; set; }
    }
    public class StateSaleConfiguration : IEntityTypeConfiguration<StateSale>
    {
        public void Configure(EntityTypeBuilder<StateSale> builder)
        {
            builder.Property(t => t.Value)
            .IsRequired();

            builder.HasMany(x => x.Invoices).WithOne(z => z.State).HasForeignKey(z => z.State_Id);
            builder.HasMany(x => x.PreInvoices).WithOne(z => z.State).HasForeignKey(z => z.State_Id);



        }
    }
}
