using Data.Repositories;
using Entities.Sale;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DataInitializer
{
    public class UserTypeDataInitializer : IDataInitializer
    {
        private readonly IRepository<UserType> repository;
        public UserTypeDataInitializer(IRepository<UserType> repository)
        {
            this.repository = repository;
        }
        public void InitializeData()
        {
            repository.AddRange(new[]
            {
                new UserType
                {
                    Value = "Mechanic"
                }
            });
        }
    }
}
