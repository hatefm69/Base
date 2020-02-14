using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.BS
{
    public class Contact:BaseEntity
    {
        public string Value { get; set; }
        public ContactType ContactType { get; set; }
        public int ContactType_Id { get; set; }
        public Branch Branch { get; set; }
        public int Branch_Id { get; set; }
    }
    public class ContactConfiguration : IEntityTypeConfiguration<Contact>
    {
        public void Configure(EntityTypeBuilder<Contact> builder)
        {
            builder.Property(p => p.Value).IsRequired().HasMaxLength(100);

            builder.HasOne(z => z.Branch).WithMany(z => z.Contacts).HasForeignKey(z => z.Branch_Id);
            builder.HasOne(z => z.ContactType).WithMany(z => z.Contacts).HasForeignKey(z => z.ContactType_Id);
        }
    }
}
