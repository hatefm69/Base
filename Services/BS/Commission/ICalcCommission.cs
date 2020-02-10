using Source.Entities.Sale.BaseSale;
using Source.Entities.User;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Services.BS.Commission
{
    public interface ICalcCommission
    {
        Task CalcAll();
    }
}