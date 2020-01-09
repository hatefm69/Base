using AutoMapper;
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
    public class CommissionDTO : BaseDto<CommissionDTO, Entities.Commission.Commission>
    {
        public User.UserDTO User { get; set; }
        public int Value { get; set; }
        public CommisionTypeDTO CommissionType { get; set; }
  
    }
}
