using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.BS
{
    public class SaleRoleType:BaseEntity
    {
        public string Value { get; set; }
        public IEnumerable<Sale.SaleRole> SaleRoles { get; set; }
    }
    public class SaleRoleTypeConfiguration : IEntityTypeConfiguration<SaleRoleType>
    {
        public void Configure(EntityTypeBuilder<SaleRoleType> builder)
        {
            builder.Property(p => p.Value).IsRequired().HasMaxLength(100);
            builder.HasMany(z => z.SaleRoles).WithOne(z => z.SaleRoleType).HasForeignKey(z => z.SaleRoleType_Id);
        }
    }
}
