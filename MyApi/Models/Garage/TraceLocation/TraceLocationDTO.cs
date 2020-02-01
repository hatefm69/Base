using MyApi.Models.Garage.Car;
using Source.Web.Models.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebFramework.Api;

namespace MyApi.Models.Garage.TraceLocation
{
    public class TraceLocationDTO : BaseDto<TraceLocationDTO, Entities.Location.TraceLocation>
    {
        public string Location { get; set; }
        public string Name { get; set; }
        public int User_Id { get; set; }
        public UserDTO User { get; set; }
        public int Car_Id { get; set; }
        public CarDTO Car { get; set; }
    }
}
