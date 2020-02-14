using Entities.Sale;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebFramework.Api;

namespace MyApi.Models.ImportInvoice
{
    public class InvoiceDDTO:BaseDto<InvoiceDDTO, InvoiceD>
    {
        public ProductBaseDTO ProductBase { get; set; }
        public int Product_QTY { get; set; }

        public decimal Product_Price { get; set; }

        public decimal CommitionValue { get; set; }
        //public int CommisionType_Id { get; set; }
    }
}
