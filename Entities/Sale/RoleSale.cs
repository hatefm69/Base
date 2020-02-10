using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Source.Entities.Sale.Invoice;
using Source.Entities.Sale.PreInvoice;
using Source.Entities.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Sale
{
    public class RoleSale : BaseEntity
    {
        public int? Invoice_Id { get; set; }
        public Invoice Invoice { get; set; }
        public User User { get; set; }
        public int User_Id { get; set; }
        public UserType Type { get; set; }
        public int Type_Id { get; set; }
        public int? PreInvoice_Id { get; set; }
        public PreInvoice PreInvoice { get; set; }
    }
    public class SaleConfiguration : IEntityTypeConfiguration<RoleSale>
    {
        public void Configure(EntityTypeBuilder<RoleSale> builder)
        {
            builder.HasOne(z => z.User).WithMany(z => z.RoleSales).HasForeignKey(z => z.User_Id);
            builder.HasOne(z => z.Type).WithMany(z => z.RoleSales).HasForeignKey(z => z.Type_Id);

            builder.HasOne(z => z.Invoice).WithMany(z => z.RoleSales).HasForeignKey(z => z.Type_Id);
            builder.HasOne(z => z.PreInvoice).WithMany(z => z.RoleSales).HasForeignKey(z => z.Type_Id);
        }
    }

    public class UserType : BaseEntity
    {
        public string Value{ get; set; }
        public ICollection<RoleSale> RoleSales { get; set; }

    }
}
