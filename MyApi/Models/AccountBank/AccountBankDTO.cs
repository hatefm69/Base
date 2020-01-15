using Source.Web.Models.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebFramework.Api;

namespace MyApi.Models.AccountBank
{
    public class AccountBankDTO : BaseDto<AccountBankDTO, Entities.AccountBank.AccountBank>
    {
        public int User_Id { get; set; }
        public  UserDTO User { get; set; }

        public string AccountNumber { get; set; }
        public string AccountName { get; set; }
        /// <summary>
        /// International Bank Account Number 
        /// </summary>
        public string IBAN { get; set; }
        public string BankName { get; set; }
        public string CVV2 { get; set; }
        public string Exprestion { get; set; }
    }
}
