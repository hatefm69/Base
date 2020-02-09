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
   public class BranchDTO : BaseDto<BranchDTO, Entities.Sale.Branch.Branch>
    {
        public string Branch_Code { get; set; }
        public string Branch_Name { get; set; }
        //public virtual ICollection<Contact.ContactDTO> Contacts { get; set; }
        //public virtual ICollection<Invoice.InvoiceDTO> Invoices { get; set; }
        //public virtual ICollection<PreInvoice.PreInvoiceDTO> PreInvoices { get; set; }
    }

    public class BranchByImageDTO : BaseDto<BranchByImageDTO, Entities.Sale.Branch.Branch>
    {
        public string Branch_Code { get; set; }
        public string Branch_Name { get; set; }
        public string Content { get; set; }
        public string url { get; set; }
        public virtual ICollection<Contact.ContactDTO> Contacts { get; set; }
        //public virtual ICollection<Contact.ContactDTO> Contacts { get; set; }
        //public virtual ICollection<Invoice.InvoiceDTO> Invoices { get; set; }
        //public virtual ICollection<PreInvoice.PreInvoiceDTO> PreInvoices { get; set; }
    }
}
