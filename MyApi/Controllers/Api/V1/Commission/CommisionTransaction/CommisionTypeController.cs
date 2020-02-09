using Data.Repositories;
using Entities;
using Entities.Commission;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Source.Web.Models.Commission;
using Source.Web.Models.Commission.CommisionType;
using System;
using System.Collections.Generic;
using System.Text;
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
}
