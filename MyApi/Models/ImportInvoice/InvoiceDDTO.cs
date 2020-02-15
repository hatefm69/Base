using AutoMapper;
using Entities.Sale;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebFramework.Api;

namespace MyApi.Models.ImportInvoice
{
    public class InvoiceDDTO : BaseDto<InvoiceDDTO, InvoiceD>
    {
        public ProductBaseDTO ProductBase { get; set; }
        public int Product_QTY { get; set; }

        public decimal Product_Price { get; set; }

        public decimal CommitionValue { get; set; }


        public override void CustomMappings(IMappingExpression<InvoiceD, InvoiceDDTO> mapping)
        {
            mapping.ForMember(z => z.Product_QTY, x => x.MapFrom(z => z.Qty));
            mapping.ForMember(z => z.Product_Price, x => x.MapFrom(z => z.Money));

            mapping.ForMember(z => z.ProductBase, x => x.MapFrom(z => z.ProductBase));


            mapping.ForMember(z => z.CommitionValue, x => x.MapFrom(c => !c.Operators.Any()? c.Operators.FirstOrDefault().Price:0m ));

             


        }
        public override void CustomMappingsReverse(IMappingExpression<InvoiceDDTO, InvoiceD> mapping)
        {
            mapping.ForMember(z => z.Qty, x => x.MapFrom(z => z.Product_QTY));
            mapping.ForMember(z => z.Money, x => x.MapFrom(z => z.Product_Price));
            mapping.ForMember(z => z.Operators, x => x.MapFrom(c => new[] { new Operator { Price = c.CommitionValue }
            }));
            mapping.ForMember(z => z.ProductBase, x => x.MapFrom(z => z.ProductBase));

        }

        //public int CommisionType_Id { get; set; }
    }
}
