using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Data.Repositories;
using Entities.FilesUpload;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Source.Web.Models.Sale.Branch;
using WebFramework.Api;

namespace Source.Web.V1.Controllers.Branch
{
    [ApiVersion("1")]
    [ControllerName("Branch")]
    public class Branch2Controller : BaseController
    {
        public IRepository<Entities.Sale.Branch.Branch> branchRepository { get; set; }
        public IRepository<File> fileRepository { get; set; }
        public IRepository<FileType> fileTypeRepository { get; set; }
        public Branch2Controller(IRepository<Entities.Sale.Branch.Branch> branchRepository, IRepository<FileType> fileTypeRepository, IRepository<File> fileRepository)
        {
            this.fileTypeRepository = fileTypeRepository;
            this.fileRepository = fileRepository;
            this.branchRepository = branchRepository;
        }
        [HttpGet("[action]/{id:int}")]
        public async Task<IActionResult> GetByImage(int id)
        {
            var t = await fileRepository.TableNoTracking.FirstOrDefaultAsync(z => z.AttachId == id && z.AttachType == "Branch");



            var b = await System.IO.File.ReadAllBytesAsync(t.Path + "/" + t.FileName);

            return File(b, t.FileType.MIME_Type);
        }

        [HttpPut("[action]")]
        public async Task<IActionResult> SetImage(int id, IFormFile file, CancellationToken cancellationToken)
        {
            var type = fileTypeRepository.TableNoTracking.FirstOrDefault(z => z.MIME_Type == file.ContentType);
            if (type == null)
            {
                var extension = file.FileName.Substring(file.FileName.LastIndexOf(".") + 1);
                type = new FileType { Extension = extension, MIME_Type = file.ContentType, Value = file.ContentType };
                await fileTypeRepository.AddAsync(type, cancellationToken);

            }

            await fileRepository.AddAsync(new File
            {
                AttachType = "Branch",
                AttachId = id,
                Path = "",
                FileName = file.FileName,
                FileType_Id = type.Id
            }, cancellationToken);



            return Ok();


        }

    }
    public class BranchController : CrudController<Models.Sale.Branch.BranchDTO, Models.Sale.Branch.BranchVM, Entities.Sale.Branch.Branch>
    {
        public IRepository<Entities.Sale.Branch.Branch> branchRepository { get; set; }
        public IRepository<File> fileRepository { get; set; }
        public IRepository<FileType> fileTypeRepository { get; set; }
        public BranchController(IRepository<Entities.Sale.Branch.Branch> branchRepository, IRepository<FileType> fileTypeRepository, IRepository<File> fileRepository) : base(branchRepository)
        {
            this.fileTypeRepository = fileTypeRepository;
            this.fileRepository = fileRepository;
            this.branchRepository = branchRepository;
        }
      

    }
}