using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Source.Entities.Sale.Product
{
    //وضعیت تائید کالا توسط مکانیک
    public class  StateProduct:BaseEntity
    {
        //Confirmation,
        //NotConfirmation
        public string Value { get; set; }
        public virtual ICollection<Product> Products { get; set; }
    }
    public class StateProductConfiguration : IEntityTypeConfiguration<StateProduct>
    {
        public void Configure(EntityTypeBuilder<StateProduct> builder)
        {
            builder.Property(t => t.Value)
            .IsRequired();
        }
    }
}
