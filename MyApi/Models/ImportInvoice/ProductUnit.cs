using Entities.BS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebFramework.Api;

namespace MyApi.Models.ImportInvoice
{

    public class ProductUnitDTO : BaseDto<ProductUnitDTO, Unit>
    {
        public string Value { get; set; }
    }
}
