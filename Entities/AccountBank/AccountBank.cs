using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.AccountBank
{
    public class AccountBank:BaseEntity
    {
        public Source.Entities.User.User User { get; set; }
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
