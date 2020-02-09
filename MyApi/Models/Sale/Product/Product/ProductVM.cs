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
        public int Product_QTY { get; set; }
        public decimal Product_Price { get; set; }
        //public int ProductBase_Id { get; set; }
        public virtual ProductBaseVM ProductBase { get; set; }
        //public int? Product_State_Id { get; set; }
        public virtual StateProductVM Product_State { get; set; }
        //public int? Preinvoice_Id { get; set; }
        //public PreInvoice.PreInvoiceVM PreInvoice { get; set; }
        //public int? Invoice_Id { get; set; }
        //public Invoice.InvoiceVM Invoice { get; set; }
    }
}
