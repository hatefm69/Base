using MyApi.Models.Garage.TraceLocation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebFramework.Api;

namespace MyApi.Models.Garage.Car
{
    public class CarDTO : BaseDto<CarDTO, Entities.Garage.Car.Car>
    {
        public string Name { get; set; }
        public virtual ICollection<Feature.FeatureDTO> Features { get; set; }
        public ICollection<TraceLocationDTO> TraceLocations { get; set; }
    }
}
