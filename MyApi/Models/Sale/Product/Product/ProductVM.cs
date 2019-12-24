using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using WebFramework.Api;

namespace Source.Web.Models.Sale.Product
{
    //اقلام درون فاکتور . پیش فاکتور
    public class ProductVM : BaseDto<ProductVM, Entities.Sale.Product.Product>
    {
        public ProductBaseVM ProductBase { get; set; }
        public int Product_QTY { get; set; }
        public StateProductVM Product_State { get; set; }
        public decimal Product_Price { get; set; }
    }
}
