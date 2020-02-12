using Data.Repositories;
using Entities;
using Entities.Commission;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Source.Web.Models.Commission;
using Source.Web.Models.Commission.CommisionType;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebFramework.Api;

namespace Source.Entities.Commission
{
    //نوع کامیشن خرید. عضویت . فالور هست
    public class CommisionTransactionController : CrudController<CommisionTransactionDTO, CommisionTransactionVM, CommisionTransaction>
    {
        public CommisionTransactionController(IRepository<CommisionTransaction> repository) : base(repository)
        {

        }
    }
    [ApiVersion("1")]
    [Authorize]
    [ControllerName("CommisionTransaction")]
    public class CommisionTransactionForMechanicController : BaseController
    {
        private readonly IRepository<CommisionTransaction> repository;
        public CommisionTransactionForMechanicController(IRepository<CommisionTransaction> repository)
        {
            this.repository = repository;
        }

        [HttpGet("{userName}")]
        public async Task<ApiResult<List<CommisionTransactionVM>>> getMyCommition(string userName)
        {
            return await repository.TableNoTracking.Where(z => z.User.UserName == userName).Select(z => CommisionTransactionVM.FromEntity(z)).ToListAsync();
        }

    }
}
