using AutoMapper;
using Entities.BS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebFramework.Api;

namespace MyApi.Models.ImportInvoice
{
    public class ProductBaseDTO:BaseDto<ProductBaseDTO,ProductBase>
    {
     
            public string Product_Name { get; set; }
            public string Product_Code { get; set; }
            public virtual int Unit_Id { get; set; }

            public ProductUnitDTO Unit { get; set; }
        //public ICollection<ProductDTO> Products { get; set; }
        //public Commission.CommissionDTO Commission { get; set; }
        //public int? Commission_Id { get; set; }
        public override void CustomMappings(IMappingExpression<ProductBase, ProductBaseDTO> mapping)
        {
            mapping.ForMember(x => x.Product_Code, c => c.MapFrom(p => p.Code));
            mapping.ForMember(x => x.Product_Name, c => c.MapFrom(p => p.Value));

        }
        public override void CustomMappingsReverse(IMappingExpression<ProductBaseDTO, ProductBase> mapping)
        {
            mapping.ForMember(x => x.Code, c => c.MapFrom(p => p.Product_Code));
            mapping.ForMember(x => x.Value, c => c.MapFrom(p => p.Product_Name));
        }

    }
}
