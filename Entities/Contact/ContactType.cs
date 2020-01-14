using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Source.Entities.Contact
{
    // نوع تماس
    public class ContactType:BaseEntity
    {
        public string Value{ get; set; }
        public virtual ICollection<Contact> Contacts { get; set; }
    }
    public class ContactTypeConfiguration : IEntityTypeConfiguration<ContactType>
    {
        public void Configure(EntityTypeBuilder<ContactType> builder)
        {
            builder.Property(z => z.Value).IsRequired();
        }
    }
}
