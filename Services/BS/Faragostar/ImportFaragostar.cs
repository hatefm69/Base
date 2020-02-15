using Common;
using Data.Repositories;
using Entities.BS;
using Entities.Sale;
using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Services.BS.Faragostar
{
    public class ImportFaragostar : IScopedDependency, IImportFaragostar
    {
        private readonly IRepository<InvoiceH> repositoryInvoiceH;
        private readonly IRepository<InvoiceD> repositoryInvoiceD;
        private readonly IRepository<ProductBase> repositoryProductBase;
        private readonly IRepository<Branch> repositoryBranch;
        private readonly IRepository<Unit> repositoryUnit;
        private readonly IRepository<OperatorType> repositoryOperatorType;

        public ImportFaragostar(IRepository<InvoiceH> repositoryInvoiceH, IRepository<InvoiceD> repositoryInvoiceD, IRepository<ProductBase> repositoryProductBase, IRepository<Branch> repositoryBranch, IRepository<Unit> repositoryUnit, IRepository<OperatorType> repositoryOperatorType)
        {
            this.repositoryInvoiceH = repositoryInvoiceH;
            this.repositoryInvoiceD = repositoryInvoiceD;
            this.repositoryProductBase = repositoryProductBase;
            this.repositoryBranch = repositoryBranch;
            this.repositoryUnit = repositoryUnit;
            this.repositoryOperatorType = repositoryOperatorType;
        }
        public async Task<int> ImportFaragostarSalinvch(InvoiceH invoiceH)
        {

            var existProducts = await repositoryProductBase.TableNoTracking.Select(z => z.Code).ToListAsync();

            var products = invoiceH.InvoiceDs.Select(z => z.ProductBase);
            var oldProduct = products.Where(z => existProducts.Contains(z.Code)).ToList();
            var newProduct = products.Where(z => !existProducts.Contains(z.Code)).ToList();

            var existUnit = await repositoryUnit.TableNoTracking.ToListAsync();
            var units = invoiceH.InvoiceDs.Select(z => z.ProductBase.Unit.Value).Distinct();





            newProduct.ToList().ForEach((y) =>
            {
                if (!existUnit.Where(x => x.Value == y.Unit.Value).Any())
                {

                      repositoryUnit.Add(y.Unit, false);
                }
                else
                {
                    y.Unit_Id = existUnit.First(x => x.Value == y.Unit.Value).Id;
                    y.Unit = null;
                }
            });

            await repositoryProductBase.AddRangeAsync(newProduct, CancellationToken.None, false);

            if (invoiceH.Branch == null)
                return 0;

            var branch = await repositoryBranch.TableNoTracking.FirstOrDefaultAsync(z => z.Code == invoiceH.Branch.Code);

            branch = SaveBranch(invoiceH, branch);
            invoiceH.Branch_Id = branch.Id;
            invoiceH.Branch = null;





          


            //invoiceH.InvoiceDs.ToList().ForEach((x) =>
            //{
            //    var unit = units.FirstOrDefault(z => z.Value == x.ProductBase.Unit.Value);
            //    if (unit != null)
            //    {
            //        x.ProductBase.Unit_Id = unit.Id;
            //    }else
            //    {
            //        x.ProductBase.Unit =
            //    }
            //    (z => z.ProductBase.Unit).Distinct();
            //}); 



            var invoiceDs = invoiceH.InvoiceDs.ToList();

            //var products2 = oldProduct.Union(newProduct).ToList();
            invoiceH.InvoiceDs = SaveInvdocDs(invoiceH, invoiceDs, repositoryProductBase.TableNoTracking.ToList());
            
            repositoryInvoiceH.AddAsync(invoiceH, CancellationToken.None, true).Wait();

            return 1;

        }

        private IEnumerable<InvoiceD> SaveInvdocDs(InvoiceH invoiceH, List<InvoiceD> invoiceDs, List<ProductBase> products2)
        {
            //repositoryProductBase.AddRange(products2, false);
            var commition = repositoryOperatorType.TableNoTracking.FirstOrDefault(x => x.Value == "کامیشن");
            if(commition==null)
            {
                commition = new OperatorType();
                commition.TypeValue = OperatorValue.Increase;
                commition.Priority = 1;
                commition.OperatorMoneyValue = OperatorMoneyValue.Percent;
                commition.Value = "کامیشن";
                repositoryOperatorType.Add(commition, false);
            }
            invoiceDs.ForEach((x) =>
            {
                x.ProductBase_Id = products2.First(z => x.ProductBase.Code == z.Code).Id;
                x.ProductBase = null;
                var first = x.Operators.First();

                first.OperatorType_Id = commition.Id;
                x.Operators = new[] { first};


            });
            return invoiceDs.ToList();
        }

        private Branch SaveBranch(InvoiceH invoiceH, Branch branch)
        {
            if (branch == null)
            {
                branch = new Branch
                {
                    Code = invoiceH.Branch.Code,
                    Name = invoiceH.Branch.Name
                };
                //ذحیره شعبه
                //  await repositoryBranch.AddAsync(branch, CancellationToken.None, false);
            }
            repositoryBranch.AddOrUpdate(branch, false);
            return branch;
        }
    }
}
