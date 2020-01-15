using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Source.Entities.Sale.Product
{
    //باندل کالاها
    public class ProductBundle:BaseEntity
    {
        public int Product_Id { get; set; }
        public virtual ProductBase Product { get; set; }
        public bool Active { get; set; }
        public DateTime StartDate_Dm { get; set; }
        public string StartDate_Ds { get; set; }
        public DateTime EndDate_Dm { get; set; }
        public string EndDate_Ds { get; set; }
        public int Qty { get; set; }
        public string PackName { get; set; }
    }
    public class ProductBundleConfiguration : IEntityTypeConfiguration<ProductBundle>
    {
        public void Configure(EntityTypeBuilder<ProductBundle> builder)
        {
            builder.Property(z => z.PackName).IsRequired();
            builder.Property(z => z.EndDate_Ds).IsRequired();
            builder.Property(z => z.EndDate_Dm).IsRequired();
            builder.Property(z => z.StartDate_Dm).IsRequired();
            builder.Property(z => z.StartDate_Ds).IsRequired();
            builder.Property(z => z.Active).IsRequired();
        }
    }
}
