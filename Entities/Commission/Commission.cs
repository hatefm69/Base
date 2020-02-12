//using Entities;
//using Entities.Sale;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Metadata.Builders;
//using Source.Entities.Sale.Product;
//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace Source.Entities.Commission
//{
//    // انتصاب کامیشن به کالا
//    public class Commission:BaseEntity
//    {
//        public int Product_Id { get; set; }
//        public virtual ProductBase Product { get; set; }
//        public int Value { get; set; }
//        public virtual CommisionType CommissionType { get; set; }
//        public int CommissionType_Id { get; set; }
//        public UserType UserType { get; set; }
//        public int UserType_Id { get; set; }
//    }
//    public class CommissionConfiguration : IEntityTypeConfiguration<Commission>
//    {
//        public void Configure(EntityTypeBuilder<Commission> builder)
//        {
//            builder.Property(t => t.Value).IsRequired();

//            builder.HasOne(x => x.CommissionType).WithMany(z => z.Commissions).HasForeignKey(c => c.CommissionType_Id);

//            builder.HasOne(x => x.Product).WithOne(z => z.Commission).HasForeignKey<Commission>(c => c.Product_Id);



//        }
//    }
//}
