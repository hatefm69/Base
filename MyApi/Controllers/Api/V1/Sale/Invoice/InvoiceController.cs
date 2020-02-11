using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Common;
using Common.HttpClient;
using Common.Security;
using Data.Repositories;
using Entities.QR;
using Entities.Sale;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.Extensions.Configuration;
using MyApi.Models;
using MyApi.Models.QR;
using Source.Entities.User;
using Source.Web.Models.Sale.Branch;
using Source.Web.Models.Sale.Invoice;
using Source.Web.Models.Sale.Product;
using WebFramework.Api;

namespace Source.Web.V1.Controllers.Invoice
{

    //public class ee
    //{
    //    private static IQueryable<TSource> DistinctBy<TSource, TKey>(this IQueryable<TSource> source, Expression<Func<TSource, TKey>> keySelector)
    //    {
    //        return source.GroupBy(keySelector).Select(x => x.FirstOrDefault());
    //    }
    //}

    [ApiVersion("1")]
    [ControllerName("Invoice")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]// api/v1/[controller]
    public class InvoiceFaragostarController : ControllerBase
    {
        IRepository<Entities.Sale.Invoice.Invoice> repositoryInvoice;
        IRepository<Entities.Sale.Branch.Branch> repositoryBranch;
        IRepository<Entities.Sale.Product.ProductBase> repositoryProductBase;
        IRepository<Entities.Sale.Product.ProductUnit> repositoryProductUnit;
        IRepository<RoleSale> repositoryRoleSale;
        IConfiguration Configuration;
        private SiteSettings _siteSetting;

        public InvoiceFaragostarController(
                 IRepository<Entities.Sale.Invoice.Invoice> repositoryInvoice,
          IRepository<Entities.Sale.Branch.Branch> repositoryBranch,
          IRepository<Entities.Sale.Product.ProductBase> repositoryProductBase
            , IRepository<Entities.Sale.Product.ProductUnit> repositoryProductUnit,
           IConfiguration Configuration,
            IRepository<RoleSale> repositoryRoleSale
            )
        {
            this.repositoryInvoice = repositoryInvoice;
            this.repositoryBranch = repositoryBranch;
            this.repositoryProductBase = repositoryProductBase;
            this.repositoryProductUnit = repositoryProductUnit;
            this.Configuration = Configuration;
            this.repositoryRoleSale = repositoryRoleSale;

            _siteSetting = Configuration.GetSection(nameof(SiteSettings)).Get<SiteSettings>();

        }

        private async Task<ApiResult<User>> registerEndUser(UserDto endUser)
        {
            return await new Connect<UserDto, ApiResult<User>>().Post("https://token.dinavision.org/api/v1/Faragostar/RegisterEndUser", endUser, "https://token.dinavision.org/api/v1/users/Token");
        }
 

        [HttpPost("Faragostar/[action]")]
        public async Task<ApiResult<string>> SetInvoiceFaragostar([FromBody]InvoiceFaragostarDTO invoiceModel, CancellationToken cancellationToken)
        {

            var r = await registerEndUser(new UserDto()
            {
                Age = 0,
                Email = $"{invoiceModel.PhoneNmber}@dinawin.com",
                Gender = GenderType.Male,
                FullName = invoiceModel.Salcust_Tp,
                UserName = invoiceModel.PhoneNmber
            });



            if (!r.IsSuccess)
            {
                return new ApiResult<string>(false, ApiResultStatusCode.ServerError, string.Empty, r.Message);
            }


            var list = repositoryProductBase.TableNoTracking.Select(z => z.Product_Code).ToList();

            var product = invoiceModel.Products.Where(z => list.Contains(z.ProductBase.Product_Code));
            var newProduct = invoiceModel.Products.Where(z => !list.Contains(z.ProductBase.Product_Code));
            //ذخیره کالا جدید
            var newProductEntity = newProduct.Select(z => z.ToEntity().ProductBase).ToList();
            await repositoryProductBase.AddRangeAsync(newProductEntity, cancellationToken, false);

            var branch = repositoryBranch.TableNoTracking.FirstOrDefaultAsync(z => z.Branch_Code == invoiceModel.Branch.Branch_Code).Result;

            if (branch == null)
            {
                branch = new Entities.Sale.Branch.Branch
                {
                    Branch_Code = invoiceModel.Branch.Branch_Code,
                    Branch_Name = invoiceModel.Branch.Branch_Name
                };
                //ذحیره شعبه
                await repositoryBranch.AddAsync(branch, cancellationToken, false);
            }
            invoiceModel.Branch_Id = branch.Id;
            invoiceModel.Branch = null;

            invoiceModel.Products = (newProduct.Union(product)).ToList().Select(z => new ProductOnFactorDTO
            {
                ProductBase = z.ProductBase, //ProductBaseDTO.FromEntity(z.ProductBase.First(x => x.ProductBase.Product_Code == z.Product_Code).ProductBase),
                Product_Price = invoiceModel.Products.First(x => x.ProductBase.Product_Code == z.ProductBase.Product_Code).Product_Price,
                Product_QTY = invoiceModel.Products.First(x => x.ProductBase.Product_Code == z.ProductBase.Product_Code).Product_QTY
            }).ToList();

            var p = invoiceModel.Products.ToList();

            invoiceModel.Products = p.ToList();

            var t = invoiceModel.Products.Select(z => z.ProductBase.Unit.ToEntity()).GroupBy(z => z.Value).ToList().Select(z => z.FirstOrDefault()).ToList();

            await repositoryProductUnit.AddRangeAsync(t.ToList(), cancellationToken, false);

            p.ForEach((w) =>
            {
                {
                    w.ProductBase.Unit_Id = t.FirstOrDefault(z => z.Value == w.ProductBase.Unit.Value).Id;
                }
            });



            var entity = invoiceModel.ToEntity();

            await repositoryInvoice.AddAsync(entity, cancellationToken, true);

            var oRoleSale = new RoleSale
            {
                Invoice_Id = entity.Id,
                UserType_Id = 1,
                User_Id = r.Data.Id
            };
 

            if (oRoleSale.Id > 0)
            {
                return Ok(createQr(invoiceModel));
            }

            return BadRequest();
        }

        private string createQr(InvoiceFaragostarDTO invoiceModel)
        {

            var t = new QRCodeDTO
            {
                User_Id = invoiceModel.Salcust_Cu,
                Invoice_Code = invoiceModel.Invoice_Code,
                Mechanical_Code = (invoiceModel.User_Id ?? 0).ToString(),
                //Date_Dm = DateTime.Now
            };

            //var g = MyApi.Models.QR.QRCodeDTO.FromEntity(t);
            var gg = t.ToJson(t);

            return gg.Encrypt(_siteSetting.PassKeyEncrypt);
            //gg.Encrypt()

        }
        [HttpGet("[action]")]
        public async Task<ApiResult<InvoiceCustomerVM>> GetInvoiceFaragostarQR(string QR)
        {
            var src = QR.Decrypt(_siteSetting.PassKeyEncrypt);
            var r = QRCodeDTO.FromJson(src);



            var model = await repositoryInvoice.TableNoTracking.Include(z => z.RoleSales).Include(z => z.Products).ThenInclude(z => z.ProductBase).ThenInclude(z => z.Unit).Include(z => z.Branch).ThenInclude(x => x.Contacts).FirstOrDefaultAsync(z => z.Invoice_Code == r.Invoice_Code);


            model.RoleSales = model.RoleSales.Where(z => z.UserType.Value != "Mechanic").ToList();



            return InvoiceCustomerVM.FromEntity(model);
        }
    }

    [ApiVersion("1")]
    public class InvoiceController : CrudController<Models.Sale.Invoice.InvoiceDTO, Models.Sale.Invoice.InvoiceCustomerVM, Entities.Sale.Invoice.Invoice>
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