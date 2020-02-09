using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Source.Web.Models.Sale.Invoice;
using Source.Web.Models.Sale.PreInvoice;
using System;
using System.Collections.Generic;
using System.Text;
using WebFramework.Api;

namespace Source.Web.Models.Sale.BaseSale//Source.Entities.Sale.BaseSale
{
    //وضعیت فاکتور  و پیش فاکتور
    public class StateSaleVM : BaseDto<StateSaleVM, Entities.Sale.BaseSale.StateSale>
    {
        //Seen,
        //NotSeen
        public string Value { get; set; }
        //public virtual ICollection<InvoiceVM> Invoices { get; set; }
        //public virtual ICollection<PreInvoiceVM> PreInvoices { get; set; }
    }
}
