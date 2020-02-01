using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Source.Entities.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Location
{
    public class PointLocationByAdmin : BaseEntity
    {
        public string Location { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public int User_Id { get; set; }
        public virtual User User { get; set; }
    }
    public class PointLocationByAdminConfiguration : IEntityTypeConfiguration<PointLocationByAdmin>
    {
        public void Configure(EntityTypeBuilder<PointLocationByAdmin> builder)
        {
            builder.Property(z => z.User).IsRequired();


            builder.HasOne(z => z.User).WithMany(z => z.PointLocationByAdmin).HasForeignKey(z => z.User_Id);

        }
    }
}
