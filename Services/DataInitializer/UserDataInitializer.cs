using Data.Repositories;
using Entities;
using Microsoft.AspNetCore.Identity;
using Source.Entities.User;
using System.Linq;

namespace Services.DataInitializer
{
    public class UserDataInitializer : IDataInitializer
    {
        private readonly IUserRepository userRepository;

        public UserDataInitializer(IUserRepository userRepository, UserManager<User> userManager)
        {
            this.userRepository = userRepository;
            UserManager = userManager;
        }

        private readonly UserManager<User> UserManager;
        public void InitializeData()
        {
            if (!userRepository.TableNoTracking.Any(p => p.UserName == "Admin"))
            {

                var result = UserManager.CreateAsync(new User
                {
                    EmailConfirmed = false,
                    PhoneNumber="989191945072",
                    TwoFactorEnabled=false,
                    LockoutEnabled=false,
                    AccessFailedCount=0,
                    IsActive=true,
                    Salcust_Si=0,
                    UserName = "Admin",
                    Email = "admin@site.com",
                    Age = 25,
                    FullName = "administrator",
                    Gender = GenderType.Male,
                    //PasswordHash=
                    //AccountBank = new Entities.AccountBank.AccountBank
                    //{
                    //    AccountName = "test"
                    //}

                }, "1234567").Result ;
            }
        }
    }
}
