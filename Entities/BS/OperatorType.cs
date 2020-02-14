using Entities.Sale;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.BS
{
    public class OperatorType:BaseEntity
    {
        public string Value { get; set; }
        public OperatorValue TypeValue { get; set; }
        public OperatorMoneyValue OperatorMoneyValue { get; set; }
        public byte  Priority { get; set; }
        public IEnumerable<Operator> Operators { get; set; }
    }

    public class OperatorTypeConfiguration : IEntityTypeConfiguration<OperatorType>
    {
        public void Configure(EntityTypeBuilder<OperatorType> builder)
        {
            builder.Property(p => p.Value).IsRequired().HasMaxLength(100);
            builder.Property(p => p.Priority).IsRequired();
            builder.HasMany(z => z.Operators).WithOne(z => z.OperatorType).HasForeignKey(z => z.OperatorType_Id);
        }
    }

    public enum OperatorValue
    {
        Increase=1,
        Decrease=-1
    }
    public enum OperatorMoneyValue
    {
        Percent = 1,
        Amount = 2
    }



}
