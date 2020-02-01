using Entities.Garage.Feature;
using Entities.Location;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Garage.Car
{
   public class Car:BaseEntity
    {
        public string Name { get; set; }
        public virtual ICollection<Feature.Feature> Features { get; set; }
        public virtual ICollection<TraceLocation> TraceLocations { get; set; }
    }
    public class CarConfiguration : IEntityTypeConfiguration<Car>
    {
        public void Configure(EntityTypeBuilder<Car> builder)
        {
            builder.Property(z => z.Name).IsRequired();
            builder.HasMany(z => z.Features).WithOne(z => z.Car).HasForeignKey(z => z.Car_Id);
        }
    }
}
