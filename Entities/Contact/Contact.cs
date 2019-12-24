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
        public virtual ContactType ContactType { get; set; }
        public string Value { get; set; }
        public virtual User.User User { get; set; }
        public virtual Branch Branch { get; set; }
    }
    public class ContactConfiguration : IEntityTypeConfiguration<Contact>
    {
        public void Configure(EntityTypeBuilder<Contact> builder)
        {
            builder.Property(z => z.Value).IsRequired();
        }
    }
}
