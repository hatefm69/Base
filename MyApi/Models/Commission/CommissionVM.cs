using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Source.Web.Models.Commission.CommisionType;
using System;
using System.Collections.Generic;
using System.Text;
using WebFramework.Api;

namespace Source.Web.Models.Commission
{
    // انتصاب کامیشن
    public class CommissionVM : BaseDto<CommissionVM, Entities.Commission.Commission>
    {
        //public User.UserVM User { get; set; }
        public int Value { get; set; }
        public CommisionTypeVM CommissionType { get; set; }
    }
}
