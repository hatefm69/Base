using AutoMapper;
using Entities.Sale;
using Services.BS.Sale;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebFramework.Api;

namespace MyApi.Models.ImportInvoice
{
    //فاکتور فراگستر
    public class InvoiceHDTO : BaseDto<InvoiceHDTO, InvoiceH>
    {
        public string Invoice_Code { get; set; }
        public string Salcust_Cu { get; set; }
        public string Salcust_Tp { get; set; }
        public string PhoneNmber { get; set; }
        public int Salcust_Si { get; set; }
        public DateTime Date_Dm { get; set; }
        public string Date_Ds { get; set; }
        public Guid UniqeCode { get; set; }
        public int? Branch_Id { get; set; }

        public BranchDTO Branch { get; set; }
        public int? User_Id { get; set; }
        public virtual Models.UserDto User { get; set; }
        public virtual ICollection<InvoiceDDTO> Products { get; set; }

        //public override void CustomMappings(IMappingExpression<Entities.Sale.Invoice.Invoice, InvoiceFaragostarDTO> mappingExpression)
        //{
        //    //mappingExpression.ForMember(
        //    //    desc => desc.Branch_Name,
        //    //    config => config.MapFrom(src => src.Branch.Branch_Name));
        //}
    }
    public class InvoiceFaragostarDTO : BaseDto<InvoiceFaragostarDTO,InvoiceH>
    {
        public string Invoice_Code { get; set; }
        public DateTime Date_Dm { get; set; }
        public string Date_Ds { get; set; }
        public Guid UniqeCode { get; set; }
        public int? Branch_Id { get; set; }
        public BranchDTO Branch { get; set; }
        public virtual UserDto User { get; set; }
        //public virtual StateDTO State { get; set; }
        public virtual ICollection<InvoiceDDTO> Products { get; set; }

        public string Salcust_Cu { get; set; }
        public string Salcust_Tp { get; set; }
        public string PhoneNmber { get; set; }
        public int Salcust_Si { get; set; }
        public int? User_Id { get; set; }
        //public override void CustomMappings(IMappingExpression<Invoice, InvoiceFaragostarDTO> mappingExpression)
        //{

        //    mappingExpression.ForMember(
        //        desc => desc.Branch_Name,
        //        config => config.MapFrom(src => src.Branch.Branch_Name));
        //}
        //public override void CustomMappings(IMappingExpression<InvoiceH, InvoiceFaragostarDTO> mapping)
        //{
        //    mapping.ForMember(z => z.Branch, x => x.MapFrom(y => y.Branch));
        //}
  
    }
}
