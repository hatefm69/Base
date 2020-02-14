using Data.Repositories;
using Entities.BS;
using Entities.Sale;
using Microsoft.EntityFrameworkCore;
using MyApi.Models.ImportInvoice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Services.BS.Faragostar
{
    public class ImportFaragostar
    {
        private readonly IRepository<InvoiceH> repositoryInvoiceH;
        private readonly IRepository<InvoiceD> repositoryInvoiceD;
        private readonly IRepository<ProductBase> repositoryProductBase;
        private readonly IRepository<Branch> repositoryBranch;

        public ImportFaragostar(IRepository<InvoiceH> repositoryInvoiceH, IRepository<InvoiceD> repositoryInvoiceD, IRepository<ProductBase> repositoryProductBase, IRepository<Branch> repositoryBranch)
        {
            this.repositoryInvoiceH = repositoryInvoiceH;
            this.repositoryInvoiceD = repositoryInvoiceD;
            this.repositoryProductBase = repositoryProductBase;
            this.repositoryBranch = repositoryBranch;
        }
        public async Task<int> ImportFaragostarSalinvch(InvoiceH invoiceH)
        {

            var existProducts =await repositoryProductBase.TableNoTracking.Select(z => z.Code).ToListAsync();

            var products= invoiceH.InvoiceDs.Select(z => z.ProductBase);
            var oldProduct = products.Where(z => existProducts.Contains(z.Code));
            var newProduct = products.Where(z => !existProducts.Contains(z.Code));
            await repositoryProductBase.AddRangeAsync(newProduct, CancellationToken.None, false);

            if (invoiceH.Branch != null)
                return 0;

            var branch = await repositoryBranch.TableNoTracking.FirstOrDefaultAsync(z => z.Code==invoiceH.Branch.Code);

 
            if (branch == null)
            {
                branch = new  Branch
                {
                    Code = invoiceH.Branch.Code,
                    Name = invoiceH.Branch.Name
                };
                //ذحیره شعبه
                await repositoryBranch.AddAsync(branch, CancellationToken.None, false);
            }
            invoiceH.Branch_Id = branch.Id;
            invoiceH.Branch = null;

            var invoiceDs = invoiceH.InvoiceDs.ToList();

            var products2 = oldProduct.Union(newProduct).ToList();

            invoiceDs.ForEach((x) =>
            {
                x.ProductBase_Id = products2.First(z => x.ProductBase.Code == z.Code).Id;
                x.ProductBase = null;

            });
            invoiceH.InvoiceDs = invoiceDs.ToList();

            repositoryInvoiceH.AddAsync(invoiceH, CancellationToken.None, true).Wait();

            return 1;

        }
    }
}
