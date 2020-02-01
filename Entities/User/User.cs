using Entities;
using Entities.Commission;
using Entities.Garage.Car;
using Entities.Garage.Driver;
using Entities.Location;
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
        public int? AccountBank_ID { get; set; }
        public virtual ICollection<CommisionTransaction> CommisionTransactions { get; set; }
        public virtual ICollection<Source.Entities.Contact.Contact> Contacts { get; set; }
        public virtual ICollection<Source.Entities.Sale.Invoice.Invoice> Invoices { get; set; }
        public virtual ICollection<Source.Entities.Sale.PreInvoice.PreInvoice> PreInvoices { get; set; }
        public virtual ICollection<PointLocationByAdmin> PointLocationByAdmin { get; set; }
        public virtual ICollection<TraceLocation> TraceLocations { get;  set; }
        public virtual ICollection<Car> Cars { get; set; }
        public virtual ICollection<Driver> Drivers { get; set; }
    }

    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.Property(p => p.UserName).IsRequired().HasMaxLength(100);
            builder.Property(p => p.Email).IsRequired().HasMaxLength(100).IsUnicode();

            //builder.HasOne(z => z.AccountBank).WithOne(z => z.User).HasForeignKey<AccountBank>(z => z.User_Id);

            builder.HasMany(z => z.CommisionTransactions).WithOne(z => z.User).HasForeignKey(z => z.User_Id);
            builder.HasMany(z => z.Contacts).WithOne(z => z.User).HasForeignKey(z => z.User_Id);
            builder.HasMany(z => z.Invoices).WithOne(z => z.User).HasForeignKey(z => z.User_Id);
            builder.HasMany(z => z.PreInvoices).WithOne(z => z.User).HasForeignKey(z => z.User_Id);
            builder.HasMany(z => z.CommisionTransactions).WithOne(z => z.User).HasForeignKey(z => z.User_Id);
            builder.HasMany(z => z.PointLocationByAdmin).WithOne(z => z.User).HasForeignKey(z => z.User_Id);
            builder.HasMany(z => z.TraceLocations).WithOne(z => z.User).HasForeignKey(z => z.User_Id);
            builder.HasMany(z => z.Cars).WithOne(z => z.User).HasForeignKey(z => z.User_Id);

            builder.HasMany(z => z.Drivers).WithOne(z => z.User).HasForeignKey(z => z.User_Id);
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
