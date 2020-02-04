using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Common.Security;
using Data.Repositories;
using Entities.QR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Source.Web.Models.Sale.Branch;
using Source.Web.Models.Sale.Invoice;
using Source.Web.Models.Sale.Product;
using WebFramework.Api;

namespace Source.Web.V1.Controllers.Invoice
{

    [ApiVersion("1")]
    [ControllerName("Invoice")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]// api/v1/[controller]
    public class InvoiceFaragostarController : ControllerBase
    {
        IRepository<Entities.Sale.Invoice.Invoice> repositoryInvoice;
        IRepository<Entities.Sale.Branch.Branch> repositoryBranch;
        IRepository<Entities.Sale.Product.ProductBase> repositoryProductBase;

        public InvoiceFaragostarController(
                 IRepository<Entities.Sale.Invoice.Invoice> repositoryInvoice,
          IRepository<Entities.Sale.Branch.Branch> repositoryBranch,
          IRepository<Entities.Sale.Product.ProductBase> repositoryProductBase

            )
        {
            this.repositoryInvoice = repositoryInvoice;
            this.repositoryBranch = repositoryBranch;
            this.repositoryProductBase = repositoryProductBase;
        }
        [HttpPost("Faragostar/[action]")]
        public async Task<ApiResult> SetInvoiceFaragostar([FromBody]InvoiceFaragostarDTO invoiceModel, QRCode qrModel, CancellationToken cancellationToken)
        {

            //var list = invoiceModel.Products.ToList().Select(z => z.ProductBase.Product_Code).ToList();

            var list = repositoryProductBase.TableNoTracking.Select(z => z.Product_Code).ToList();

            var product = invoiceModel.Products.Where(z => list.Contains(z.ProductBase.Product_Code));
            var newProduct = invoiceModel.Products.Where(z => !list.Contains(z.ProductBase.Product_Code));
            //ذخیره کالا جدید
            var newProductEntity = newProduct.Select(z => z.ToEntity().ProductBase).ToList();
            await repositoryProductBase.AddRangeAsync(newProductEntity, cancellationToken, false);

            var branch = repositoryBranch.TableNoTracking.FirstOrDefaultAsync(z => z.Branch_Code == invoiceModel.Branch.Branch_Code).Result;

            if (branch == null)
            {
                //ذحیره شعبه
                await repositoryBranch.AddAsync(branch, cancellationToken, false);
            }

            invoiceModel.Branch = BranchDTO.FromEntity(branch);

            invoiceModel.Products.First();
            invoiceModel.Products = (newProduct.Union(product)).ToList().Select(z => new ProductOnFactorDTO
            {
                ProductBase = z.ProductBase, //ProductBaseDTO.FromEntity(z.ProductBase.First(x => x.ProductBase.Product_Code == z.Product_Code).ProductBase),
                Product_Price = invoiceModel.Products.First(x => x.ProductBase.Product_Code == z.ProductBase.Product_Code).Product_Price,
                Product_QTY = invoiceModel.Products.First(x => x.ProductBase.Product_Code == z.ProductBase.Product_Code).Product_QTY
            }).ToList();


            var entity = invoiceModel.ToEntity();

            await repositoryInvoice.AddAsync(entity, cancellationToken, true);

            return Ok();
        }
    }

    [ApiVersion("1")]
    public class InvoiceController : CrudController<Models.Sale.Invoice.InvoiceDTO, Models.Sale.Invoice.InvoiceVM, Entities.Sale.Invoice.Invoice>
    {
        public IRepository<Entities.Sale.Invoice.Invoice> repositoryInvoice;
        public IRepository<Entities.Sale.Branch.Branch> repositoryBranch;
        public IRepository<Entities.Sale.Product.ProductBase> repositoryProductBase;

        public InvoiceController(
                 IRepository<Entities.Sale.Invoice.Invoice> repositoryInvoice,
          IRepository<Entities.Sale.Branch.Branch> repositoryBranch,
          IRepository<Entities.Sale.Product.ProductBase> repositoryProductBase

            ) : base(repositoryInvoice)
        {
            this.repositoryInvoice = repositoryInvoice;
            this.repositoryBranch = repositoryBranch;
            this.repositoryProductBase = repositoryProductBase;
        }
  


    }
}