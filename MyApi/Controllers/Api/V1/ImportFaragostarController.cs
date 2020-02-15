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
    public class ImportFaragostarController : BaseController
    {
        public async Task<ApiResult> ImportFaragostarSalinvch(IImportFaragostar import, InvoiceFaragostarDTO invoiceModel, CancellationToken cancellationToken)
        {
           var invoiceDto = invoiceModel.ToEntity();
            await import.ImportFaragostarSalinvch(invoiceDto);
            return Ok();
        }
    }
}