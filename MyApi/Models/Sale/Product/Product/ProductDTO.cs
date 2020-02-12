using AutoMapper;
using Entities;
using Entities.Sale;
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
        public int Product_QTY { get; set; }
        public decimal Product_Price { get; set; }
        public int ProductBase_Id { get; set; }
        //public virtual ProductBaseDTO ProductBase { get; set; }
        public int? Product_State_Id { get; set; }
        //public virtual StateProductDTO Product_State { get; set; }
        public int? Preinvoice_Id { get; set; }
        //public PreInvoice.PreInvoiceDTO PreInvoice { get; set; }
        public int? Invoice_Id { get; set; }
        //public Invoice.InvoiceDTO Invoice { get; set; }
        public override void CustomMappings(IMappingExpression<Entities.Sale.Product.Product, ProductDTO> mappingExpression)
        {
            //mappingExpression.ForMember(
            //    desc => desc.Product_Code,
            //    config => config.MapFrom(src => src.ProductBase.Product_Code));
        }
    }
    public class ProductOnFactorDTO : BaseDto<ProductOnFactorDTO, Entities.Sale.Product.Product>
    {
        public ProductBaseFaragostarDTO ProductBase { get; set; }
        public int Product_QTY { get; set; }
        public StateProductDTO Product_State { get; set; }
        public decimal Product_Price { get; set; }
        public ICollection<ApiCommition> ApiCommitions { get; set; }
    }

    public class ApiCommition
    {
        public string commition_Tp { get; set; }
        public decimal Profit { get; set; }
        public decimal Price { get; set; }
    }

    //public class CommitionType
    //{
    //    public decimal CommitionPrice { get; set; }
    //    public UserType Commition { get; set; }
    //}
}
