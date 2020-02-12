using Entities;
using Entities.Sale;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Source.Entities.Sale.BaseSale;
using System;
using System.Collections.Generic;
using System.Text;

namespace Source.Entities.Sale.PreInvoice
{
    //پیش فاکتور
    public class PreInvoice : BaseEntity
    {
        public int Invoice_Code { get; set; }
        public DateTime Date_Dm { get; set; }
        public string Date_Ds { get; set; }
        public ICollection<RoleSale> RoleSales { get; set; }
 
        public int? Branch_Id { get; set; }
        public virtual Branch.Branch Branch { get; set; }
        public int? Invoice_Id { get; set; }
        public virtual Invoice.Invoice Invoice{ get; set; }
        public int? State_Id { get; set; }
        public virtual StateSale State { get; set; }
        public IEnumerable<Product.Product> Products { get; set; }
    }
    public class PreInvoiceConfiguration : IEntityTypeConfiguration<PreInvoice>
    {
        public void Configure(EntityTypeBuilder<PreInvoice> builder)
        {
            builder.Property(t => t.Invoice_Code)
                    .IsRequired();
            builder.HasOne(z => z.State).WithMany(z => z.PreInvoices).HasForeignKey(z => z.State_Id);
            //builder.HasMany(z => z.RoleSales).WithOne(z => z.PreInvoice).HasForeignKey(z => z.PreInvoice_Id);
            builder.HasOne(z => z.Branch).WithMany(z => z.PreInvoices).HasForeignKey(z => z.Branch_Id);
            builder.HasOne(z => z.Invoice).WithOne(z => z.PreInvoice).HasForeignKey<Invoice.Invoice>(z => z.PreInvoice_Id);
            builder.HasMany(z => z.Products).WithOne(z => z.PreInvoice).HasForeignKey(z => z.Preinvoice_Id);

        }
    }
}
