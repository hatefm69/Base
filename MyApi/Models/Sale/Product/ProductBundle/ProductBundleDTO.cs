using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using WebFramework.Api;

namespace Source.Web.Models.Sale.Product
{
    //باندل کالاها
    public class ProductBundleDTO : BaseDto<ProductBundleDTO, Entities.Sale.Product.ProductBundle>
    {
        public int Product_Id { get; set; }
        //public virtual ProductBaseDTO Product { get; set; }
        public bool Active { get; set; }
        public DateTime StartDate_Dm { get; set; }
        public string StartDate_Ds { get; set; }
        public DateTime EndDate_Dm { get; set; }
        public string EndDate_Ds { get; set; }
        public int Qty { get; set; }
        public string PackName { get; set; }
    }
}
