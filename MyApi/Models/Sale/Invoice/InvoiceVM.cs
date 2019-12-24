using Source.Web.Models.Sale.BaseSale;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebFramework.Api;

namespace Source.Web.Models.Sale.Invoice
{
    //فاکتور
    public class InvoiceVM : BaseDto<InvoiceVM, Entities.Sale.Invoice.Invoice>
    {
        public StateSaleVM State { get; set; }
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
