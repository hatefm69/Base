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
    public class ContactVM : BaseDto<ContactVM, Entities.Contact.Contact>
    {
        public ContactTypeVM ContactType { get; set; }
        public string Value { get; set; }
        //public User User { get; set; }
        public BranchVM Branch { get; set; }
    }
}
