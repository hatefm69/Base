using Source.Web.Models.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebFramework.Api;

namespace MyApi.Models.Garage.PointLocationByAdmin
{
    public class PointLocationByAdminDTO : BaseDto<PointLocationByAdminDTO, Entities.Location.PointLocationByAdmin>
    {
        public string Location { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public int User_Id { get; set; }
        public UserDTO User { get; set; }
    }
}
