using AutoMapper;
using Entities.BS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebFramework.Api;

namespace MyApi.Models.ImportInvoice
{
    public class BranchDTO:BaseDto<BranchDTO,Branch>
    {
        public string Branch_Name { get; set; }
        public string Branch_Code { get; set; }
        public override void CustomMappings(IMappingExpression<Branch, BranchDTO> mapping)
        {
            mapping.ForMember(z => z.Branch_Code, x => x.MapFrom(c => c.Code));
            mapping.ForMember(z => z.Branch_Name, x => x.MapFrom(c => c.Name));

     
        }
        public override void CustomMappingsReverse(IMappingExpression<BranchDTO, Branch> mapping)
        {
            mapping.ForMember(z => z.Code, x => x.MapFrom(c => c.Branch_Code));
            mapping.ForMember(z => z.Name, x => x.MapFrom(c => c.Branch_Name));
        }
    }
}
