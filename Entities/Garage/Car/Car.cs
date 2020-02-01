using Entities.Garage.Feature;
using Entities.Location;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Source.Entities.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Garage.Car
{
    public class Car : BaseEntity
    {
        public string Name { get; set; }
        public virtual ICollection<Feature.Feature> Features { get; set; }
        public virtual ICollection<TraceLocation> TraceLocations { get; set; }
        public int User_Id { get; set; }
        public User User { get; set; }
        public virtual ICollection<Driver.Driver> Drivers { get; set; }
        public virtual ICollection<DeclareLocationCar> DeclareLocationCar { get; set; }
    }
    public class CarConfiguration : IEntityTypeConfiguration<Car>
    {
        public void Configure(EntityTypeBuilder<Car> builder)
        {
            builder.Property(z => z.Name).IsRequired();
            builder.HasMany(z => z.Features).WithOne(z => z.Car).HasForeignKey(z => z.Car_Id);
            builder.HasOne(z => z.User).WithMany(z => z.Cars).HasForeignKey(z => z.User_Id);
            builder.HasMany(z => z.Drivers).WithOne(z => z.Car).HasForeignKey(z => z.Car_Id);
            builder.HasMany(z => z.DeclareLocationCar).WithOne(z => z.Car).HasForeignKey(z => z.Car_Id);
            builder.HasMany(z => z.TraceLocations).WithOne(z => z.Car).HasForeignKey(z => z.Car_Id);
        }
    }
}
