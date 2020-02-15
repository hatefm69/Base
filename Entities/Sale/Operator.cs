using Entities.BS;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Sale
{
    public class Operator:BaseEntity
    {
        public OperatorType OperatorType { get; set; }
        public int OperatorType_Id { get; set; }
        public InvoiceD InvoiceD { get; set; }
        public int InvoiceD_Id { get; set; }
        public decimal Price{ get; set; }
        //public InvoiceD InvoiceD { get; set; }
        //public int InvoiceD_Id { get; set; }
    }
    public class OperatorConfiguration : IEntityTypeConfiguration<Operator>
    {
        public void Configure(EntityTypeBuilder<Operator> builder)
        {
            builder.HasOne(z => z.OperatorType).WithMany(z => z.Operators).HasForeignKey(z => z.OperatorType_Id);
            builder.HasOne(z => z.InvoiceD).WithMany(z => z.Operators).HasForeignKey(z => z.InvoiceD_Id);
        }
    }
}
