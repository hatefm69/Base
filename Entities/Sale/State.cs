using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Sale
{
    public class State:BaseEntity
    {
        public string Value { get; set; }
        public IEnumerable<InvoiceH> InvoiceHs { get; set; }
        public IEnumerable<InvoiceD> InvoiceDs { get; set; }
    }
    public class StateConfiguration : IEntityTypeConfiguration<State>
    {
        public void Configure(EntityTypeBuilder<State> builder)
        {
            builder.Property(z => z.Value).IsRequired().HasMaxLength(100);

            builder.HasMany(z => z.InvoiceHs).WithOne(z => z.State).HasForeignKey(z => z.State_Id);
            builder.HasMany(z => z.InvoiceDs).WithOne(z => z.State).HasForeignKey(z => z.State_Id);
        }
    }
}
