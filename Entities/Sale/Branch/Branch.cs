using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Source.Entities.Sale.Branch
{
    //شعبه ها
   public class Branch:BaseEntity
    {
        public string Branch_Name{ get; set; }
        public virtual IEnumerable<Contact.Contact> Contact{ get; set; }
    }
    public class BranchConfiguration : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.Property(t => t.Branch_Name)
                    .IsRequired();
        }
    }
}
