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
        public Invoice? Invoice { get; set; }
        public User? User { get; set; }
        public int? User_Id { get; set; }
        public UserType? UserType { get; set; }
        public int? UserType_Id { get; set; }
        //public int? PreInvoice_Id { get; set; }
        //public PreInvoice? PreInvoice { get; set; }
    }
    public class RoleSaleConfiguration : IEntityTypeConfiguration<RoleSale>
    {
        public void Configure(EntityTypeBuilder<RoleSale> builder)
        {
            builder.HasOne(z => z.User).WithMany(z => z.RoleSales).HasForeignKey(z => z.User_Id);
            builder.HasOne(z => z.UserType).WithMany(z => z.RoleSales).HasForeignKey(z => z.UserType_Id);

            builder.HasOne(z => z.Invoice).WithMany(z => z.RoleSales).HasForeignKey(z => z.UserType_Id);
            //builder.HasOne(z => z.PreInvoice).WithMany(z => z.RoleSales).HasForeignKey(z => z.UserType_Id);
        }
    }

    public class UserType : BaseEntity
    {
        public string Value{ get; set; }
        public ICollection<RoleSale> RoleSales { get; set; }
        //public ICollection<Source.Entities.Commission.Commission> Commissions { get; set; }

    }
    public class UserTypeConfiguration : IEntityTypeConfiguration<UserType>
    {
        public void Configure(EntityTypeBuilder<UserType> builder)
        {
            //builder.HasMany(z => z.Commissions).WithOne(z => z.UserType).HasForeignKey(z => z.UserType_Id);
            builder.HasMany(z => z.RoleSales).WithOne(z => z.UserType).HasForeignKey(z => z.UserType_Id);

        }
    }
}
