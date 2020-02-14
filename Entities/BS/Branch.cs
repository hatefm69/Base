using Entities.Sale;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.BS
{
    public class Branch:BaseEntity
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public IEnumerable<Contact> Contacts { get; set; }
        public IEnumerable<InvoiceH> InvoiceHs { get; set; }
    }
    public class BranchConfiguration : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.Property(p => p.Name).IsRequired().HasMaxLength(100);
            builder.Property(p => p.Code).IsRequired().HasMaxLength(50);
            builder.HasMany(z => z.Contacts).WithOne(z => z.Branch).HasForeignKey(z => z.Branch_Id);
            builder.HasMany(z => z.InvoiceHs).WithOne(z => z.Branch).HasForeignKey(z => z.Branch_Id);
        }
    }
}
