using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Data.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebFramework.Api;

namespace Source.Web.V1.Controllers.Invoice
{
    [ApiVersion("1")]
    [AllowAnonymous]
    public class InvoiceController : CrudController<Models.Sale.Invoice.InvoiceDTO, Models.Sale.Invoice.InvoiceVM, Entities.Sale.Invoice.Invoice>
    {
        public InvoiceController(IRepository<Entities.Sale.Invoice.Invoice> repository) : base(repository)
        {
        }
    }
}