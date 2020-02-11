using Entities.Sale;
using MyApi.Models;
using Source.Entities.Sale.Invoice;
using Source.Web.Models.Sale.Invoice;
using Source.Web.Models.Sale.PreInvoice;
 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebFramework.Api;

namespace Source.Web.Models.Sale
{
    public class RoleSaleVM : BaseDto<RoleSaleVM, RoleSale>
    {
        public int? Invoice_Id { get; set; }
        public InvoiceDTO Invoice { get; set; }
        public UserDto User { get; set; }
        public int User_Id { get; set; }
        public UserTypeVM UserType { get; set; }
        public int UserType_Id { get; set; }
        public int? PreInvoice_Id { get; set; }
        public PreInvoiceVM PreInvoice { get; set; }
    }
}
