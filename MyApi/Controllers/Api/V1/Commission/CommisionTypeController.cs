using Data.Repositories;
using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Source.Web.Models.Commission.CommisionType;
using System;
using System.Collections.Generic;
using System.Text;
using WebFramework.Api;

namespace Source.Entities.Commission
{
    //نوع کامیشن خرید. عضویت . فالور هست
    public class CommisionTypeController : CrudController<CommisionTypeDTO, CommisionTypeVM, CommisionType>
    {
        public CommisionTypeController(IRepository<CommisionType> repository) : base(repository)
        {
        }

    }
}
