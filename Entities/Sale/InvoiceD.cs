using Entities.BS;
using Entities.Demand;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Sale
{
    public class InvoiceD : BaseEntity
    {
        public int InvoiceH_Id { get; set; }
        public InvoiceH InvoiceH { get; set; }
        public decimal Money { get; set; }
        public decimal Qty { get; set; }
        public IEnumerable<Operator> Operators { get; set; }

        public ProductBase ProductBase { get; set; }
        public int ProductBase_Id { get; set; }
        public TransAction TransAction { get; set; }
        public int? TransAction_Id { get; set; }
        public State State { get; set; }
        public int? State_Id { get; set; }
    }
    public class InvoiceDConfiguration : IEntityTypeConfiguration<InvoiceD>
    {
        public void Configure(EntityTypeBuilder<InvoiceD> builder)
        {
     
            builder.HasMany(z => z.Operators).WithOne(z => z.InvoiceD).HasForeignKey(z => z.InvoiceD_Id);
            builder.HasOne(z => z.InvoiceH).WithMany(z => z.InvoiceDs).HasForeignKey(z => z.InvoiceH_Id);
            builder.HasOne(z => z.ProductBase).WithMany(z => z.InvoiceDs).HasForeignKey(z => z.ProductBase_Id);

            builder.HasOne(z => z.TransAction).WithOne(z => z.InvoiceD).HasForeignKey<TransAction>(z => z.InvoiceD_Id);
            builder.HasOne(z => z.State).WithMany(z => z.InvoiceDs).HasForeignKey(z => z.State_Id);
        }
    }
}
