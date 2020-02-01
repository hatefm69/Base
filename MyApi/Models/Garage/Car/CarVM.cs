using MyApi.Models.Garage.TraceLocation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebFramework.Api;

namespace MyApi.Models.Garage.Car
{
    public class CarVM :BaseDto<CarVM, Entities.Garage.Car.Car>
    {
        public string Name { get; set; }
        public virtual ICollection<Feature.FeatureVM> Features { get; set; }
        public ICollection<TraceLocationVM> TraceLocations { get; set; }
    }
}
