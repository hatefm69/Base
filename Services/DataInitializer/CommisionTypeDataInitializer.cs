using Data.Repositories;
using Source.Entities.Commission;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Services.DataInitializer
{
    public class CommisionTypeDataInitializer : IDataInitializer
    {
        private readonly IRepository<CommisionType> repository;

        public CommisionTypeDataInitializer(IRepository<CommisionType> repository)
        {
            this.repository = repository;
        }

        public void InitializeData()
        {

            if (!repository.TableNoTracking.Any())
            {
                repository.Add(new CommisionType {Value = "مبلغی" }, false);
                repository.Add(new CommisionType {Value = "درصدی" });
            }

        }
    }
}
