using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.BS
{
    public class Branch:BaseEntity
    {
        public string Value { get; set; }
        public IEnumerable<Contact> Contacts { get; set; }
    }
    public class BranchConfiguration : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.Property(p => p.Value).IsRequired().HasMaxLength(100);
            builder.HasMany(z => z.Contacts).WithOne(z => z.Branch).HasForeignKey(z => z.Branch_Id);
        }
    }
}
