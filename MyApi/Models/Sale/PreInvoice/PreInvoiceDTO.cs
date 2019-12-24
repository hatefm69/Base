using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Source.Entities.Sale.BaseSale;
using System;
using System.Collections.Generic;
using System.Text;
using WebFramework.Api;

namespace Source.Web.Models.Sale.PreInvoice
{
    //پیش فاکتور
    public class PreInvoiceDTO : BaseDto<PreInvoiceDTO, Entities.Sale.PreInvoice.PreInvoice>
    {
        public StateSale State { get; set; }
        public int Invoice_Code { get; set; }
        //public User.UserVM User { get; set; }
        public DateTime Date_Dm { get; set; }
        public string Date_Ds { get; set; }
        public Branch.BranchVM Branch { get; set; }
        public IEnumerable<Product.ProductVM> Product { get; set; }
        public Invoice.InvoiceVM Invoice{ get; set; }
        public int Invoice_Id{ get; set; }
    }
}
