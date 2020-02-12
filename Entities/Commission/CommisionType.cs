using Entities;
using Entities.Commission;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Source.Entities.Sale.Product;
using System;
using System.Collections.Generic;
using System.Text;

namespace Source.Entities.Commission
{
//نوع کامیشن خرید. عضویت . فالور هست
    public class CommisionType:BaseEntity
    {
        //Invoice,
        //Follower,
        //Other
        public string Value { get; set; }
        //public virtual ICollection<Commission> Commissions { get; set; }
        public IEnumerable<CommisionTransaction> CommisionTransactions { get; set; }

        public ICollection<Product> Products { get; set; }


    }
    public class CommisionTypeConfiguration : IEntityTypeConfiguration<CommisionType>
    {
        public void Configure(EntityTypeBuilder<CommisionType> builder)
        {
            builder.Property(t => t.Value).IsRequired();
            //builder.HasMany(x => x.Commissions).WithOne(z => z.CommissionType).HasForeignKey(c => c.CommissionType_Id);
            builder.HasMany(x => x.CommisionTransactions).WithOne(z => z.CommisionType).HasForeignKey(c => c.CommisionType_Id);

            builder.HasMany(z => z.Products).WithOne(z => z.CommisionType).HasForeignKey(z => z.CommisionType_Id);
        }
    }
}
