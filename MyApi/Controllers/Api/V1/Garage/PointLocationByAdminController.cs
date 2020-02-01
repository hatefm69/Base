using Data.Repositories;
using Entities.Garage.Car;
using Entities.Location;
using MyApi.Models.Garage.PointLocationByAdmin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebFramework.Api;

namespace MyApi.Controllers.Api.V1.Garage
{
    public class PointLocationByAdminController : CrudController<PointLocationByAdminDTO, PointLocationByAdminVM, PointLocationByAdmin>
    {
        public PointLocationByAdminController(IRepository<PointLocationByAdmin> repository) : base(repository)
        {
        }
    }
}
