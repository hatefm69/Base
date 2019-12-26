using AutoMapper;
using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using WebFramework.Api;

namespace Source.Web.Models.Sale.Product
{
    //اقلام درون فاکتور . پیش فاکتور
    public class ProductDTO : BaseDto<ProductDTO, Entities.Sale.Product.Product>
    {
        public string Product_Code { get; set; }
        public int Product_QTY { get; set; }
        public decimal Product_Price { get; set; }
        public override void CustomMappings(IMappingExpression<Entities.Sale.Product.Product, ProductDTO> mappingExpression)
        {
            mappingExpression.ForMember(
                desc => desc.Product_Code,
                config => config.MapFrom(src => src.ProductBase.Product_Code));
        }
    }
    public class ProductOnFactorDTO : BaseDto<ProductOnFactorDTO, Entities.Sale.Product.Product>
    {
        public ProductBaseDTO ProductBase { get; set; }
        public int Product_QTY { get; set; }
        public StateProductDTO Product_State { get; set; }
        public decimal Product_Price { get; set; }
    }
}
