using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.QR
{
    //وضعیت فاکتور  و پیش فاکتور
    public class QRCode : BaseEntity<Guid>
    {
        public string Mechanical_Code { get; set; }
        public string Invoice_Code { get; set; }
        public DateTime Date_Dm { get; set; }
        public string Customer_Code { get; set; }
        public string Customer_Phone { get; set; }
    }
    public class QRCodeConfiguration : IEntityTypeConfiguration<QRCode>
    {
        public void Configure(EntityTypeBuilder<QRCode> builder)
        {
            builder.Property(t => t.Date_Dm)
            .IsRequired();

            builder.Property(t => t.Customer_Code)
      .IsRequired();

            builder.Property(t => t.Customer_Phone)
.IsRequired();

            builder.Property(t => t.Invoice_Code)
.IsRequired();
        }
    }
}
