using Entities.BS;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Sale
{
    public class InvoiceH:BaseEntity
    {
        public int Salinvch_Si { get; set; }
        public int Salinvch_Cu { get; set; }
        public string Salcust_Cu { get; set; }
        public string Salcust_Tp { get; set; }
        public DateTime Date_Dm { get; set; }
        public string Date_Ds { get; set; }
        public IEnumerable<InvoiceD> InvoiceDs { get; set; }
        public IEnumerable<SaleRole> SaleRoles { get; set; }
        public State State { get; set; }
        public int State_Id { get; set; }
        public int Branch_Id { get; set; }
        public Branch  Branch{ get; set; }
        //public IEnumerable<Operator> Operators { get; set; }
    }
    public class InvoiceHConfiguration : IEntityTypeConfiguration<InvoiceH>
    {
        public void Configure(EntityTypeBuilder<InvoiceH> builder)
        {
            builder.Property(z => z.Salinvch_Cu).IsRequired().HasMaxLength(50);
            builder.Property(z => z.Salinvch_Si).IsRequired();
            builder.Property(z => z.Salcust_Tp).IsRequired().HasMaxLength(100);
            builder.Property(z => z.Salcust_Cu).IsRequired().HasMaxLength(100);
            builder.Property(z => z.Date_Ds).IsRequired().HasMaxLength(10);
            builder.Property(z => z.Date_Dm).IsRequired();

            builder.HasMany(z => z.InvoiceDs).WithOne(z => z.InvoiceH).HasForeignKey(z => z.InvoiceH_Id);
            builder.HasMany(z => z.SaleRoles).WithOne(z => z.InvoiceH).HasForeignKey(z => z.InvoiceH_Id);
            builder.HasOne(z => z.State).WithMany   (z => z.InvoiceHs).HasForeignKey(z => z.State_Id);
            builder.HasOne(z => z.Branch).WithMany   (z => z.InvoiceHs).HasForeignKey(z => z.Branch_Id);
        }
    }
}
