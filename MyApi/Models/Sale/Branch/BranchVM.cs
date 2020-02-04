using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using WebFramework.Api;

namespace Source.Web.Models.Sale.Branch
{
    //شعبه ها
   public class BranchVM : BaseDto<BranchVM, Entities.Sale.Branch.Branch>
    {
        public string Branch_Code { get; set; }
        public string Branch_Name { get; set; }
        public virtual ICollection<Contact.ContactVM> Contacts { get; set; }
        //public virtual ICollection<Invoice.InvoiceVM> Invoices { get; set; }
        //public virtual ICollection<PreInvoice.PreInvoiceVM> PreInvoices { get; set; }
    }
}
