using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Source.Entities.Sale.Product;
using System;
using System.Collections.Generic;
using System.Text;

namespace Source.Entities.Commission
{
    // انتصاب کامیشن به کالا
    public class Commission:BaseEntity
    {
        public virtual ProductBase Product { get; set; }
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
