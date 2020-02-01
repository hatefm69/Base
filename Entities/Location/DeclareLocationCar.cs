using Entities.Garage.Car;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Source.Entities.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Location
{
    public class DeclareLocationCar : BaseEntity
    {
        public string Location { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public int Car_Id { get; set; }
        public virtual Car Car { get; set; }
    }
    public class PointLocationByAdminConfiguration : IEntityTypeConfiguration<DeclareLocationCar>
    {
        public void Configure(EntityTypeBuilder<DeclareLocationCar> builder)
        {

            builder.HasOne(z => z.Car).WithMany(z => z.DeclareLocationCar).HasForeignKey(z => z.Car_Id);

        }
    }
}
