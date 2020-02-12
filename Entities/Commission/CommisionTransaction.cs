using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Source.Entities.Commission;
using Source.Entities.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Commission
{
    public class CommisionTransaction : BaseEntity
    {
        public int CommisionType_Id { get; set; }
        public CommisionType CommisionType { get; set; }
        public string Description { get; set; }
        public string DateDs { get; set; }
        public DateTime DateDm { get; set; }
        public decimal Credit { get; set; }
        public decimal Debit { get; set; }
        public int User_Id { get; set; }
        public virtual Source.Entities.User.User User { get; set; }
    }
    public class CommisionTransactionConfiguration : IEntityTypeConfiguration<CommisionTransaction>
    {
        public void Configure(EntityTypeBuilder<CommisionTransaction> builder)
        {
            builder.Property(t => t.DateDm).IsRequired();

            builder.Property(t => t.DateDs).IsRequired();

            builder.HasOne(z => z.User).WithMany(z => z.CommisionTransactions).HasForeignKey(z => z.User_Id);

            builder.HasOne(z => z.CommisionType).WithMany(z => z.CommisionTransactions).HasForeignKey(z => z.CommisionType_Id);

        }
    }
}
