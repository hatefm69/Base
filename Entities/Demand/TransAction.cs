using Entities.Sale;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Source.Entities.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Demand
{
    public class TransAction : BaseEntity
    {
        public decimal Credit { get; set; }
        public decimal Debit { get; set; }
        public DateTime Date_Dm { get; set; }
        public string Date_Ds { get; set; }
        public string Description { get; set; }
        public User User { get; set; }
        public int User_Id { get; set; }
        public InvoiceD InvoiceD { get; set; }
        public int? InvoiceD_Id { get; set; }

    }
    public class TransActionConfiguration : IEntityTypeConfiguration<TransAction>
    {
        public void Configure(EntityTypeBuilder<TransAction> builder)
        {
            builder.Property(p => p.Date_Ds).IsRequired().HasMaxLength(10);
            builder.Property(p => p.Description).IsRequired().HasMaxLength(200);

            builder.HasOne(z => z.User).WithMany(z => z.TransActions).HasForeignKey(z => z.User_Id);
            builder.HasOne(z => z.InvoiceD).WithOne(z => z.TransAction).HasForeignKey<InvoiceD>(z => z.TransAction_Id);
        }
    }

}
