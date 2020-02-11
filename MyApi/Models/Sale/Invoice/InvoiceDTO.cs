using AutoMapper;
using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Source.Entities.Sale.BaseSale;
using Source.Web.Models.Sale.BaseSale;
using System;
using System.Collections.Generic;
using System.Text;
using WebFramework.Api;

namespace Source.Web.Models.Sale.Invoice
{
    //فاکتور
    public class InvoiceDTO : BaseDto<InvoiceDTO, Entities.Sale.Invoice.Invoice>
    {
        public string Invoice_Code { get; set; }
        public DateTime Date_Dm { get; set; }
        public string Date_Ds { get; set; }
        public Guid UniqeCode { get; set; }
        public int? Branch_Id { get; set; }
        //public Branch.BranchDTO Branch { get; set; }
        public int? UserMechanic_Id { get; set; }
        //public virtual User.UserDTO User { get; set; }
        public int? State_Id { get; set; }

        //public virtual StateSale State { get; set; }
        //public int? PreInvoice_Id { get; set; }

        //public virtual PreInvoice.PreInvoiceDTO PreInvoice { get; set; }
        public virtual ICollection<Product.ProductDTO> Products { get; set; }
        public override void CustomMappings(IMappingExpression<Entities.Sale.Invoice.Invoice, InvoiceDTO> mappingExpression)
        {
            //mappingExpression.ForMember(
            //    desc => desc.Branch_Name,
            //    config => config.MapFrom(src => src.Branch.Branch_Name));
        }
    }

    //فاکتور فراگستر
    public class InvoiceFaragostarDTO : BaseDto<InvoiceFaragostarDTO, Entities.Sale.Invoice.Invoice>
    {
        public string Invoice_Code { get; set; }
        public DateTime Date_Dm { get; set; }
        public string Date_Ds { get; set; }
        public Guid UniqeCode { get; set; }
        public int? Branch_Id { get; set; }

        public Branch.BranchDTO Branch { get; set; }
        public virtual User.UserDTO User { get; set; }
        public virtual StateSale State { get; set; }
        public virtual ICollection<Product.ProductOnFactorDTO> Products { get; set; }

        public string Salcust_Cu { get; set; }
        public string Salcust_Tp { get; set; }
        public string PhoneNmber { get; set; }
        public int Salcust_Si { get; set; }
        public int? User_Id { get; set; }
        public override void CustomMappings(IMappingExpression<Entities.Sale.Invoice.Invoice, InvoiceFaragostarDTO> mappingExpression)
        {
            //mappingExpression.ForMember(
            //    desc => desc.Branch_Name,
            //    config => config.MapFrom(src => src.Branch.Branch_Name));
        }
    }
}
