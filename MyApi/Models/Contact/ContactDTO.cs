using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Source.Web.Models.Contact.ContactType;
using Source.Web.Models.Sale.Branch;
using System;
using System.Collections.Generic;
using System.Text;
using WebFramework.Api;

namespace Source.Web.Models.Contact
{
    //جدول تماس
    public class ContactDTO : BaseDto<ContactDTO, Entities.Contact.Contact>
    {
        public virtual int ContactType_Id { get; set; }

        public virtual ContactTypeDTO ContactType { get; set; }
        public string Value { get; set; }
        //public int? User_Id { get; set; }
        //public virtual User.UserDTO User { get; set; }
        //public int? Branch_Id { get; set; }
        //public virtual BranchDTO Branch { get; set; }
    }
}
