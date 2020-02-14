using Data.Repositories;
using Source.Entities.User;
using System.Linq;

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
                repository.Add(new Role { Name = "مکانیک" ,Description="مکانیکان سایت"}, false);
                repository.Add(new Role { Name = "خریدار" ,Description= "خریداران سایت" }, false);
                repository.Add(new Role { Name = "فروشنده" ,Description= "فروشندگان سایت" }, false);
                repository.Add(new Role { Name = "ویزیتور" ,Description= "ویزیتوران سایت" }, false);
                repository.Add(new Role { Name = "مدیر",Description="مدیران سایت" });
            }
        }
    }
}
