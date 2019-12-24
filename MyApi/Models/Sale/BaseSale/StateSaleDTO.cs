using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using WebFramework.Api;

namespace Source.Web.Models.Sale.BaseSale//Source.Entities.Sale.BaseSale
{
    //وضعیت فاکتور  و پیش فاکتور
    public class StateSaleDTO : BaseDto<StateSaleDTO, Entities.Sale.BaseSale.StateSale>
    {
        //Seen,
        //NotSeen
        public string Value { get; set; }
    }
}
