using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Data.Repositories;
using Microsoft.AspNetCore.Mvc;
using Source.Web.Models.Sale.Branch;
using WebFramework.Api;

namespace Source.Web.V1.Controllers.Branch
{
    public class BranchController : CrudController<Models.Sale.Branch.BranchDTO, Models.Sale.Branch.BranchVM, Entities.Sale.Branch.Branch>
    {
        public IRepository<Entities.Sale.Branch.Branch> branchRepository { get; set; }
        //public IRepository<Entities.FilesUpload> fileRepository { get; set; }
        public BranchController(IRepository<Entities.Sale.Branch.Branch> repository) : base(repository)
        {

        }
       // [HttpGet("[action]")]
       //public async Task<BranchVM> GetByImage()
       // {
       //     branchRepository.TableNoTracking.ToList();
       // }

    }
}