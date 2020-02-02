using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Common.Security;
using Data.Repositories;
using Entities.QR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Source.Web.Models.Sale.Invoice;
using WebFramework.Api;

namespace Source.Web.V1.Controllers.Invoice
{
    [ApiVersion("1")]
    public class InvoiceController : CrudController<Models.Sale.Invoice.InvoiceDTO, Models.Sale.Invoice.InvoiceVM, Entities.Sale.Invoice.Invoice>
    {
        public IRepository<Entities.Sale.Invoice.Invoice> repository;
        public InvoiceController(IRepository<Entities.Sale.Invoice.Invoice> repository) : base(repository)
        {
        }
        [HttpGet("[action]/QR")]
        public async Task<ApiResult<Models.Sale.Invoice.InvoiceVM>> GetInvoiceQR(string QR)
        {
            var t = Newtonsoft.Json.JsonConvert.DeserializeObject<QRCode>(QR.Decrypt("laravel@$c#-dinawin3516!2018Api?"));
            var m = await repository.TableNoTracking.Where(z => z.Invoice_Code == t.Invoice_Code).FirstAsync();

            return Models.Sale.Invoice.InvoiceVM.FromEntity(m);
        }

    }
}