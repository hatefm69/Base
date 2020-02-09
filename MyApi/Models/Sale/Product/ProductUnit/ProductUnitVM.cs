using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using WebFramework.Api;

namespace Source.Web.Models.Sale.Product
{
    //واحد کالا
    public class ProductUnitVM : BaseDto<ProductUnitVM, Entities.Sale.Product.ProductUnit>
    {
        public string Value { get; set; }
        //public virtual ICollection<ProductBaseVM> ProductBases { get; set; }
    }
}
