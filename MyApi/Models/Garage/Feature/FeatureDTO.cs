using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebFramework.Api;

namespace MyApi.Models.Garage.Feature
{
    public class FeatureDTO : BaseDto<FeatureDTO, Entities.Garage.Feature.Feature>
    {
        public string Value { get; set; }
        public string File { get; set; }
        public bool IsActive { get; set; }
        public FeatureTypeDTO FeatureType { get; set; }
        public int FeatureType_Id { get; set; }
        public int Car_Id { get; set; }
        public Car.CarDTO Car { get; set; }
    }
}
