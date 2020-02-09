using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using WebFramework.Api;

namespace Source.Web.Models.Contact.ContactType
{
    // نوع تماس
    public class ContactTypeVM : BaseDto<ContactTypeVM, Entities.Contact.ContactType>
    {
        public string Value { get; set; }
        //public virtual ICollection<ContactVM> Contacts { get; set; }
    }
}
