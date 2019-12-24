using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Source.Entities.Commission
{
    // انتصاب کامیشن
    public class Commission:BaseEntity
    {
        public virtual User.User User { get; set; }
        public int Value { get; set; }
        public virtual CommisionType CommissionType { get; set; }
    }
    public class CommissionConfiguration : IEntityTypeConfiguration<Commission>
    {
        public void Configure(EntityTypeBuilder<Commission> builder)
        {
            builder.Property(t => t.Value)
            .IsRequired();
        }
    }
}
