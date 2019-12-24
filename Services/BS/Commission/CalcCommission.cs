using Data.Repositories;
using System;
using System.Collections.Generic;
using System.Text;
using Source.Entities.Commission;
using Source.Entities.Sale.Invoice;
using System.Linq;
using Source.Entities.Sale.Product;
using Entities.Commission;
using Source.Entities.User;

namespace Services.BS.Commission
{
    public class CalcCommission : ICalcCommission
    {
        
        private readonly IRepository<Source.Entities.Commission.Commission> _commissionRepository;
        private readonly IRepository<Invoice> _invoiceRepository;
        private readonly IRepository<CommisionTransaction> _commisionTransactionRepository;
        private readonly IRepository<User> _userRepository;
        public CalcCommission(IRepository<Source.Entities.Commission.Commission> commissionRepository, IRepository<Invoice> commisionRepository,
            IRepository<CommisionTransaction> commisionTransactionRepository,
            IRepository<User> userRepository
            )
        {
            
            this._userRepository = userRepository;
            this._commissionRepository = commissionRepository;
            this._invoiceRepository = commisionRepository;
            this._commisionTransactionRepository = commisionTransactionRepository;
        }

        public void Calc(string userName)
        {
            var user = _userRepository.TableNoTracking.SingleOrDefault(z => z.UserName == userName);

            var listProducts= _invoiceRepository.TableNoTracking
                .Where(z => z.User.UserName == userName).Select(z => z.Products).ToList();

            var listCommisions = _commissionRepository.TableNoTracking.ToList();

            List<Product> list = new List<Product>();

            listProducts.ForEach((z) =>
            {
                list.AddRange(z.ToList());
            });

            var l = (from c in listCommisions
                     join p in list on c.Product.Id equals p.Id
                     select new CommisionTransaction
                     {
                         Credit = c.CommissionType.Id == 1 ? c.Value : p.Product_Price * 100 / c.Value,
                         User= user,
                     }).ToList();
            _commisionTransactionRepository.DeleteRange(_commisionTransactionRepository.TableNoTracking.Where(z => z.User == user), false);
            _commisionTransactionRepository.AddRange(l, true);


        }
        public void CalcAll()
        {
            _userRepository.TableNoTracking.ToList().ForEach((x) =>
             {
                 Calc(x.UserName);
             });
        }
    }
}
