using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Data.Repositories;
using Microsoft.AspNetCore.Mvc;
using WebFramework.Api;

namespace Source.Web.V1.Controllers.Branch
{
    public class BranchController : CrudController<Models.Sale.Branch.BranchDTO, Models.Sale.Branch.BranchVM, Entities.Sale.Branch.Branch>
    {
        public BranchController(IRepository<Entities.Sale.Branch.Branch> repository) : base(repository)
        {
        }

    }
}