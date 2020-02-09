using Entities.Commission;
using Source.Entities.Commission;
using Source.Web.Models.Commission.CommisionType;
using Source.Web.Models.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebFramework.Api;

namespace Source.Web.Models.Commission
{
    public class CommisionTransactionDTO: BaseDto<CommisionTransactionDTO, CommisionTransaction>
    {
        public int CommisionType_Id { get; set; }
        public CommisionTypeDTO CommisionType { get; set; }
        public string Description { get; set; }
        public string DateDs { get; set; }
        public string DateDm { get; set; }
        public decimal Credit { get; set; }
        public decimal Debit { get; set; }
        public int User_Id { get; set; }
        public UserDTO User { get; set; }
    }
}
