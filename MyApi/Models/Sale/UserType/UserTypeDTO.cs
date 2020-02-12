using Entities.Sale;
using Source.Web.Models.Commission;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebFramework.Api;

namespace Source.Web.Models.Sale
{
    
    public class UserTypeDTO: BaseDto<UserTypeDTO, UserType>
    {
        public string Value { get; set; }
        public ICollection<RoleSaleDTO> RoleSales { get; set; }
        //public ICollection<CommissionDTO> Commissions { get; set; }
    }
}
