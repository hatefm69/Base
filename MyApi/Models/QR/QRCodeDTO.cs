using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebFramework.Api;

namespace MyApi.Models.QR
{
    public class QRCodeDTO : BaseDto<QRCodeDTO, Entities.QR.QRCode, Guid>
    {
        public string Mechanical_Code { get; set; }
        public string Invoice_Code { get; set; }
        public DateTime Date_Dm { get; set; }
        public string Customer_Code { get; set; }
        public string Customer_Phone { get; set; }
    }
}
