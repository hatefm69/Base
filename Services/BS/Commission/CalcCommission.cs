using Data.Repositories;
using System;
using System.Collections.Generic;
using System.Text;
using Source.Entities.Commission;
using Source.Entities.Sale.Invoice;
using System.Linq;
using Source.Entities.Sale.Product;
//using Entities.Commission;
using Source.Entities.User;
using Entities.Commission;
using Common;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Services.BS.Commission
{
     
    public class CalcCommission : ICalcCommission, IScopedDependency
    {
        private readonly IRepository<Source.Entities.Commission.Commission> _commissionRepository;
        private readonly IRepository<Invoice> _invoiceRepository;
        private readonly IRepository<CommisionTransaction> _commisionTransactionRepository;
        private readonly IRepository<Source.Entities.Sale.BaseSale.StateSale> _stateSaleRepository;

        private readonly IRepository<User> _userRepository;
        public CalcCommission(IRepository<Source.Entities.Commission.Commission> commissionRepository, IRepository<Invoice> commisionRepository,
            IRepository<CommisionTransaction> commisionTransactionRepository,
            IRepository<User> userRepository,
            IRepository<Source.Entities.Sale.BaseSale.StateSale> stateSaleRepository)
        {
            this._stateSaleRepository = stateSaleRepository;
            this._userRepository = userRepository;
            this._commissionRepository = commissionRepository;
            this._invoiceRepository = commisionRepository;
            this._commisionTransactionRepository = commisionTransactionRepository;
        }

        private async Task Calc(User user, List<Source.Entities.Commission.Commission> listCommisions, Source.Entities.Sale.BaseSale.StateSale stateSale)
        {
            var invoices = _invoiceRepository.TableNoTracking.Where(z => z.RoleSales.First(r=>r.Type.Value=="Mechanic").User.UserName== user.UserName);

            await invoices.ForEachAsync((x) =>
              {
                  x.Id = stateSale.Id;
              });

            var listProducts = await _invoiceRepository.TableNoTracking
                .Where(z => z.RoleSales.First(r => r.Type.Value == "Mechanic").User.UserName == user.UserName).Select(z => z.Products).ToListAsync();

            List<Product> list = new List<Product>();

            listProducts.ForEach((z) =>
            {
                list.AddRange(z.ToList());
            });

            var l = (from c in listCommisions
                     join p in list on c.Product.Id equals p.Id
                     select new CommisionTransaction
                     {
                         Credit = c.CommissionType.Value == "مبلغی" ? c.Value : p.Product_Price * 100 / c.Value,
                     }).ToList();

            await _commisionTransactionRepository.AddRangeAsync(l, System.Threading.CancellationToken.None, false);
            await _invoiceRepository.UpdateRangeAsync(invoices, System.Threading.CancellationToken.None);
        }
        public async Task CalcAll()
        {
            var stateSale = _stateSaleRepository.TableNoTracking.FirstOrDefault(a => a.Value == "محاسبه شده");
            if (stateSale == null)
            {
                stateSale = new Source.Entities.Sale.BaseSale.StateSale()
                {
                    Value = "محاسبه شده"
                };
                await _stateSaleRepository.AddAsync(stateSale, System.Threading.CancellationToken.None);
            }

            var listCommisions = _commissionRepository.TableNoTracking.ToList();

            _userRepository.TableNoTracking.ToList().ForEach(async (x) =>
             {
                 await Calc(x, listCommisions, stateSale);
             });
        }
    }
}
