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
        public int Invoice_Code { get; set; }
        public DateTime Date_Dm { get; set; }
        public string Date_Ds { get; set; }
        public int? User_Id { get; set; }
        //public virtual User.UserDTO User { get; set; }
        public int? Branch_Id { get; set; }

        //public virtual Branch.BranchDTO Branch { get; set; }
        //public int? Invoice_Id { get; set; }
        //public virtual Invoice.InvoiceDTO Invoice { get; set; }

        public int? State_Id { get; set; }
        //public virtual StateSale State { get; set; }
        public IEnumerable<Product.ProductDTO> Products { get; set; }
    }
}
