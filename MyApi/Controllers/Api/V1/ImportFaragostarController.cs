using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Entities.Sale;
using Microsoft.AspNetCore.Mvc;
using MyApi.Models.ImportInvoice;
using Services.BS.Faragostar;
using WebFramework.Api;

namespace MyApi.Controllers.Api.V1
{
    [ApiVersion("1")]
    public class ImportFaragostarController : BaseController
    {
        private readonly IImportFaragostar import;

        public ImportFaragostarController(IImportFaragostar import)
        {
            this.import = import;
        }
        [HttpPost("[action]")]
        public async Task<ApiResult> ImportFaragostarSalinvch( InvoiceFaragostarDTO invoiceModel, CancellationToken cancellationToken)
        {
            

           var invoiceH = invoiceModel.ToEntity();
   
            await import.ImportFaragostarSalinvch(invoiceH);
            return Ok();
        }
    }
}