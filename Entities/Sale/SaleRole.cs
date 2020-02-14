using Entities.BS;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Source.Entities.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Sale
{
    public class SaleRole : BaseEntity
    {
        public SaleRoleType SaleRoleType { get; set; }
        public int SaleRoleType_Id { get; set; }
        public User User { get; set; }
        public int User_Id { get; set; }

        public InvoiceH InvoiceH{ get; set; }
        public int InvoiceH_Id{ get; set; }
    }
    public class SaleRoleConfiguration : IEntityTypeConfiguration<SaleRole>
    {
        public void Configure(EntityTypeBuilder<SaleRole> builder)
        {
            builder.HasOne(z => z.SaleRoleType).WithMany(z => z.SaleRoles).HasForeignKey(z => z.SaleRoleType_Id);
            builder.HasOne(z => z.User).WithMany(z => z.SaleRoles).HasForeignKey(z => z.User_Id);
            builder.HasOne(z => z.InvoiceH).WithMany(z => z.SaleRoles).HasForeignKey(z => z.InvoiceH_Id);
        }
    }
}
