using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Source.Entities.Sale.BaseSale;
using System;
using System.Collections.Generic;
using System.Text;
using WebFramework.Api;

namespace Source.Web.Models.Sale.Invoice
{
    //فاکتور
    public class InvoiceDTO : BaseDto<InvoiceDTO, Entities.Sale.Invoice.Invoice>
    { 
        public StateSale State { get; set; }
        public int Invoice_Code { get; set; }
        //public User.UserVM User { get; set; }
        public DateTime Date_Dm { get; set; }
        public string Date_Ds { get; set; }
        public Branch.BranchVM Branch { get; set; }
        public ICollection<Product.ProductVM> Products { get; set; }
        public PreInvoice.PreInvoiceVM PreInvoice { get; set; }
        public int PreInvoice_Id { get; set; }
    }
}
