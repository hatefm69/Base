using Data.Repositories;
using Source.Entities.Commission;
using Source.Entities.Contact;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Services.DataInitializer
{
    public class ContactTypeDataInitializer : IDataInitializer
    {
        private readonly IRepository<ContactType> repository;
        public ContactTypeDataInitializer(IRepository<ContactType> repository)
        {
            this.repository = repository;
        }
        public void InitializeData()
        {
            if (!repository.TableNoTracking.Any())
            {
                repository.AddRange(new[]
                {
                    new ContactType { Value = "تلفن" },
                    new ContactType { Value = "موبایل" },
                    new ContactType { Value = "آدرس" },
                    new ContactType { Value = "مکان" },
                    new ContactType { Value = "مکان دستی" },
                    new ContactType { Value = "شغل" },

                });
            }
        }
    }
}
