using Entities.Garage.Car;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Source.Entities.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Location
{
    public class TraceLocation:BaseEntity
    {
        public string Location { get; set; }
        public string Name { get; set; }
        public int User_Id{ get; set; }
        public virtual User User{ get; set; }
        public int  Car_Id{ get; set; }
        public virtual Car Car { get; set; }
    }
    public class TraceLocationConfiguration : IEntityTypeConfiguration<TraceLocation>
    {
        public void Configure(EntityTypeBuilder<TraceLocation> builder)
        {
            builder.Property(z => z.User).IsRequired();


            builder.HasOne(z => z.Car).WithMany(z => z.TraceLocations).HasForeignKey(z => z.Car_Id);

            builder.HasOne(z => z.User).WithMany(z => z.TraceLocations).HasForeignKey(z => z.User_Id);


        }
    }
}
