using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using WebFramework.Api;

namespace Source.Web.Models.Commission.CommisionType
{
//نوع کامیشن خرید. عضویت . فالور هست
    public class CommisionTypeDTO : BaseDto<CommisionTypeDTO, Entities.Commission.CommisionType>
    {
        //Invoice,
        //Follower,
        //Other
        public string Value { get; set; }
        //public virtual ICollection<CommissionDTO> Commissions { get; set; }
    }
}
