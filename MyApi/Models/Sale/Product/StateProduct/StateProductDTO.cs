using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using WebFramework.Api;

namespace Source.Web.Models.Sale.Product
{
    //وضعیت تائید کالا توسط مکانیک
    public class StateProductDTO : BaseDto<StateProductDTO, Entities.Sale.Product.StateProduct>
    {
        //Confirmation,
        //NotConfirmation
        public string Value { get; set; }
        //public virtual ICollection<ProductDTO> Products { get; set; }
    }
}
