using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Garage.Feature
{
   
   public class Feature:BaseEntity
    {
        public string Value { get; set; }
        public string File { get; set; }
        public bool IsActive { get; set; }
        public virtual FeatureType FeatureType { get; set; }
        public int FeatureType_Id { get; set; }
        public int Car_Id { get; set; }
        public virtual Car.Car Car { get; set; }
    }
    public class PropertyConfiguration : IEntityTypeConfiguration<Feature>
    {
        public void Configure(EntityTypeBuilder<Feature> builder)
        {
            builder.Property(z => z.Value).IsRequired();
            builder.HasOne(z => z.FeatureType).WithMany(z => z.Features).HasForeignKey(z => z.FeatureType_Id);
            builder.HasOne(z => z.Car).WithMany(z => z.Features).HasForeignKey(z => z.Car_Id);

        }
    }


}
