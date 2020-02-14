using Entities;
using Entities.Demand;
using Entities.Sale;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Source.Entities.User
{
    public class User : IdentityUser<int>, IEntity
    {
        public User()
        {
            IsActive = true;
        }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; }
        public int Age { get; set; }
        public GenderType Gender { get; set; }
        public bool IsActive { get; set; }
        public int Salcust_Si { get; set; }
        public string Salcust_Cu { get; set; }
        public string Salcust_Tp { get; set; }
        public string Avatar { get; set; }
        public DateTimeOffset? LastLoginDate { get; set; }

        public IEnumerable<SaleRole> SaleRoles { get; set; }
        public IEnumerable<TransAction> TransActions { get; set; }
    }

    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.Property(p => p.UserName).IsRequired().HasMaxLength(100);
            builder.Property(p => p.Email).IsRequired().HasMaxLength(100).IsUnicode();

            builder.HasMany(z => z.SaleRoles).WithOne(z => z.User).HasForeignKey(z => z.User_Id);
            builder.HasMany(z => z.TransActions).WithOne(z => z.User).HasForeignKey(z => z.User_Id);
        }
    }

    public enum GenderType
    {
        [Display(Name = "مرد")]
        Male = 1,

        [Display(Name = "زن")]
        Female = 2
    }
}
