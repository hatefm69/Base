using Entities.Sale;
using Source.Web.Models.Commission;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebFramework.Api;

namespace Source.Web.Models.Sale
{
    public class UserTypeVM : BaseDto<UserTypeVM, UserType>
    {
        public string Value { get; set; }
        public ICollection<RoleSaleVM> RoleSales { get; set; }
        //public ICollection< CommissionVM> Commissions { get; set; }
    }
}
