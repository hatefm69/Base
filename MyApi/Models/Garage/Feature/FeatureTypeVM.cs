using Entities.Garage.Feature;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebFramework.Api;

namespace MyApi.Models.Garage.Feature
{
    public class FeatureTypeVM : BaseDto<FeatureTypeVM, Entities.Garage.Feature.FeatureType>
    {
        public string Value { get; set; }
        public FeatureTypeValue ValueType { get; set; }
        public ICollection<FeatureVM> Features { get; set; }
    }
}
