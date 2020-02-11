using AutoMapper;
using Source.Web.Models.Sale.BaseSale;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebFramework.Api;

namespace Source.Web.Models.Sale.Invoice
{
    //فاکتور
    public class InvoiceMechanicVM : BaseDto<InvoiceMechanicVM, Entities.Sale.Invoice.Invoice>
    {
        public string Invoice_Code { get; set; }
        public DateTime Date_Dm { get; set; }
        public string Date_Ds { get; set; }
        public Guid UniqeCode { get; set; }
        //public int? Branch_Id { get; set; }
        public Branch.BranchVM Branch { get; set; }
        //public int? User_Id { get; set; }
        public virtual User.UserDTO UserCustomer { get; set; }
        //public int? State_Id { get; set; }

        public virtual StateSaleVM State { get; set; }
        //public int? PreInvoice_Id { get; set; }

        //public virtual PreInvoice.PreInvoiceVM PreInvoice { get; set; }
        public virtual ICollection<Product.ProductVM> Products { get; set; }

        public override void CustomMappings(IMappingExpression<Entities.Sale.Invoice.Invoice, InvoiceMechanicVM> mapping)
        {
            mapping.ForMember(z => z.UserCustomer, c => c.MapFrom(z => z.RoleSales.FirstOrDefault(x => x.UserType.Value == "Mechanic").User));
        }
    }
}
