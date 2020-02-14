using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.BS
{
    public class ContactType: BaseEntity
    {
        public string Value { get; set; }
        public IEnumerable<Contact> Contacts { get; set; }
    }

    public class ContactTypeConfiguration : IEntityTypeConfiguration<ContactType>
    {
        public void Configure(EntityTypeBuilder<ContactType> builder)
        {
            builder.Property(p => p.Value).IsRequired().HasMaxLength(100);
            builder.HasMany(z => z.Contacts).WithOne(z => z.ContactType).HasForeignKey(z => z.ContactType_Id);
        }
    }
}
