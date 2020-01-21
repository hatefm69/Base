using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Source.Entities.Sale.Branch;
using System;
using System.Collections.Generic;
using System.Text;

namespace Source.Entities.Contact
{
    //جدول تماس
    public class Contact : BaseEntity
    {
        public virtual int ContactType_Id { get; set; }

        public virtual ContactType ContactType { get; set; }
        public string Value { get; set; }
        public int? User_Id { get; set; }
        public virtual User.User User { get; set; }
        public int? Branch_Id { get; set; }
        public virtual Branch Branch { get; set; }
    }
    public class ContactConfiguration : IEntityTypeConfiguration<Contact>
    {
        public void Configure(EntityTypeBuilder<Contact> builder)
        {
            builder.Property(z => z.Value).IsRequired();
            builder.HasOne(z => z.ContactType).WithMany(z => z.Contacts).HasForeignKey(z => z.ContactType_Id);
            builder.HasOne(z => z.Branch).WithMany(z => z.Contacts).HasForeignKey(z => z.Branch_Id);
            builder.HasOne(z => z.User).WithMany(z => z.Contacts).HasForeignKey(z => z.User_Id);
        }
    }
}
