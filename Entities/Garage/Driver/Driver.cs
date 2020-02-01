using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Source.Entities.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Garage.Driver
{
    public class Driver: BaseEntity
    {
        public int Car_Id { get; set; }
        public virtual Car.Car Car { get; set; }
        public int User_Id { get; set; }
        public virtual User User { get; set; }
    }
    public class DriverConfiguration : IEntityTypeConfiguration<Driver>
    {
        public void Configure(EntityTypeBuilder<Driver> builder)
        {
            builder.HasKey(k => new { k.Car_Id, k.User_Id });
            builder.HasOne(m => m.Car).WithMany(m => m.Drivers).HasForeignKey(k => k.Car_Id);
            builder.HasOne(m => m.User).WithMany(m => m.Drivers).HasForeignKey(k => k.User_Id);

            //builder.HasOne(m => m.Car).WithMany(m => m.).HasForeignKey(k => k.BookId);
            //builder.HasOne(m => m.Contact).WithMany(m => m.BookContacts).HasForeignKey(k => k.ContactId);
        }
    }
}
