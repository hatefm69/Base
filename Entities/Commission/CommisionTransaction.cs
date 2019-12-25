using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Source.Entities.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Commission
{
    public class CommisionTransaction : BaseEntity
    {
        public string DateDs { get; set; }
        public string DateDm { get; set; }
        public decimal Credit { get; set; }
        public decimal Debit { get; set; }
        public Source.Entities.User.User User { get; set; }
    }
    public class CommisionTransactionConfiguration : IEntityTypeConfiguration<CommisionTransaction>
    {
        public void Configure(EntityTypeBuilder<CommisionTransaction> builder)
        {
            builder.Property(t => t.DateDm).IsRequired();

            builder.Property(t => t.DateDs).IsRequired();

            //builder.Property(t => t.User).IsRequired();
        }
    }
}
