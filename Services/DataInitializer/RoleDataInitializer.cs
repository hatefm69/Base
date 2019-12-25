using Data.Repositories;
using Source.Entities.Commission;
using Source.Entities.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Services.DataInitializer
{
    public class RoleDataInitializer : IDataInitializer
    {
        private readonly IRepository<Role> repository;

        public RoleDataInitializer(IRepository<Role> repository)
        {
            this.repository = repository;
        }

        public void InitializeData()
        {
            if (!repository.TableNoTracking.Any())
            {
                repository.Add(new Role { Name = "مکانیک" ,Description="مکانیک های سایت"}, false);
                repository.Add(new Role { Name = "مدیریت",Description="مدیریت سایت" });
            }
        }
    }
}
