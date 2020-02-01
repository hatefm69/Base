using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebFramework.Api;

namespace MyApi.Models.Garage.Feature
{
    public class FeatureVM : BaseDto<FeatureVM, Entities.Garage.Feature.Feature>
    {
        public string Value { get; set; }
        public string File { get; set; }
        public bool IsActive { get; set; }
        public FeatureTypeVM FeatureType { get; set; }
        public int FeatureType_Id { get; set; }
        public int Car_Id { get; set; }
        public Car.CarVM Car { get; set; }
    }
}
