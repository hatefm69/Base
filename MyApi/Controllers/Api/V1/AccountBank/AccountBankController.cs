using Data.Repositories;
using MyApi.Models.AccountBank;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebFramework.Api;

namespace MyApi.Controllers.Api.V1.AccountBank
{
    public class AccountBankController : CrudController<AccountBankDTO, AccountBankVM, Entities.AccountBank.AccountBank>
    {
        public AccountBankController(IRepository<Entities.AccountBank.AccountBank> repository) : base(repository)
        {
        }
    }
}
