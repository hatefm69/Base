using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Source.Entities.Sale.Branch
{
    //شعبه ها
   public class Branch:BaseEntity
    {
        public string Branch_Code { get; set; }
        public string Branch_Name{ get; set; }
        public virtual ICollection<Contact.Contact> Contacts{ get; set; }
        public virtual ICollection<Invoice.Invoice> Invoices{ get; set; }
        public virtual ICollection<PreInvoice.PreInvoice> PreInvoices{ get; set; }
    }
    public class BranchConfiguration : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.Property(t => t.Branch_Name)
                    .IsRequired();

            builder.HasMany(z => z.Contacts).WithOne(z => z.Branch).HasForeignKey(z => z.Branch_Id);
            builder.HasMany(z => z.Invoices).WithOne(z => z.Branch).HasForeignKey(z => z.Branch_Id);
            builder.HasMany(z => z.PreInvoices).WithOne(z => z.Branch).HasForeignKey(z => z.Branch_Id);

        }
    }
}
