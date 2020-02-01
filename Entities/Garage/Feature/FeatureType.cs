using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Garage.Feature
{
   public class FeatureType:BaseEntity
    {
        public string Value { get; set; }
        public virtual FeatureTypeValue ValueType { get; set; }
        public virtual ICollection<Feature> Features { get; set; }
    }
    public class ContactConfiguration : IEntityTypeConfiguration<FeatureType>
    {
        public void Configure(EntityTypeBuilder<FeatureType> builder)
        {
            builder.Property(z => z.Value).IsRequired();
            builder.Property(z => z.ValueType).IsRequired();
            builder.HasMany(z => z.Features).WithOne(z => z.FeatureType).HasForeignKey(z => z.FeatureType_Id);

            //builder.HasOne(z => z.ContactType).WithMany(z => z.Contacts).HasForeignKey(z => z.ContactType_Id);
            //builder.HasOne(z => z.Branch).WithMany(z => z.Contacts).HasForeignKey(z => z.Branch_Id);
            //builder.HasOne(z => z.User).WithMany(z => z.Contacts).HasForeignKey(z => z.User_Id);
        }
    }
}
