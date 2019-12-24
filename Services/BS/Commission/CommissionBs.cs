using Data.Repositories;
using System;
using System.Collections.Generic;
using System.Text;
using Source.Entities.Commission;
using Source.Entities.Sale.Invoice;

namespace Services.BS.Commission
{
    public class CalcCommission : ICalcCommission
    {
        private readonly IRepository<Source.Entities.Commission.Commission> _commissionRepository;
        private readonly IRepository<Invoice> _commisionRepository;

        public CalcCommission(IRepository<Source.Entities.Commission.Commission> commissionRepository, IRepository<Invoice> commisionRepository)
        {
            this._commissionRepository = commissionRepository;
            this._commisionRepository = commisionRepository;
        }

        



    }

}
