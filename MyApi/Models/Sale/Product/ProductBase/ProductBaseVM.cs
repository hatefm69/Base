using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using WebFramework.Api;

namespace Source.Web.Models.Sale.Product
{
    //تعریف فاکتور
    public class ProductBaseVM : BaseDto<ProductBaseVM, Entities.Sale.Product.ProductBase>
    {
        public string Product_Name { get; set; }
        public string Product_Code { get; set; }
        //public virtual int Unit_Id { get; set; }
        public virtual ProductUnitVM Unit { get; set; }
        //public ICollection<ProductVM> Products { get; set; }
        //public Commission.CommissionVM Commission { get; set; }
        //public int? Commission_Id { get; set; }
    }
}
