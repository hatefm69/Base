using System;
using System.Collections.Generic;
//using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Data.Repositories;
using Entities.FilesUpload;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Source.Web.Models.Contact;
using Source.Web.Models.Sale.Branch;
using WebFramework.Api;

namespace Source.Web.V1.Controllers.Branch
{

    public static class s
    {
        public static async Task<bool> saveFile(this IFormFile file, string filePath)
        {
            if (file.Length > 0)
            {

                using (var fileStream = new System.IO.FileStream(filePath, System.IO.FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);

                    return true;
                }

            }
            return false;
        }
    }

    [ApiVersion("1")]
    [ControllerName("Branch")]
    public class Branch2Controller : BaseController
    {
        public IRepository<Entities.Sale.Branch.Branch> branchRepository { get; set; }
        public IRepository<File> fileRepository { get; set; }
        public IRepository<FileType> fileTypeRepository { get; set; }
        private readonly IHostingEnvironment hostingEnvironment;
        public Branch2Controller(IRepository<Entities.Sale.Branch.Branch> branchRepository, IRepository<FileType> fileTypeRepository, IRepository<File> fileRepository,
            IHostingEnvironment hostingEnvironment
            )

        {
            this.fileTypeRepository = fileTypeRepository;
            this.fileRepository = fileRepository;
            this.branchRepository = branchRepository;
            this.hostingEnvironment = hostingEnvironment;
        }

        [HttpPut("[action]")]
        public async Task<IActionResult> SetImage(int id, IFormFile file, CancellationToken cancellationToken)
        {
            var uploads = System.IO.Path.Combine(hostingEnvironment.WebRootPath, "images\\branchs", file.FileName);
            var path = System.IO.Path.Combine("images\\branchs", file.FileName);
            ;
            var a = await file.saveFile(uploads);

            var type = fileTypeRepository.TableNoTracking.FirstOrDefault(z => z.MIME_Type == file.ContentType);
            if (type == null)
            {
                var extension = file.FileName.Substring(file.FileName.LastIndexOf(".") + 1);
                type = new FileType { Extension = extension, MIME_Type = file.ContentType, Value = file.ContentType };
                await fileTypeRepository.AddAsync(type, cancellationToken);
            }

            foreach (var item in fileRepository.Table.Where(z => z.AttachId == id && z.AttachType == "Branch").ToList())
            {
                var pathDelete = System.IO.Path.Combine(hostingEnvironment.WebRootPath, item.Path);

                if (System.IO.File.Exists(pathDelete))
                    System.IO.File.Delete(pathDelete);
            }


            await fileRepository.DeleteRangeAsync(fileRepository.Table.Where(z=>z.AttachId== id && z.AttachType=="Branch").ToList(),cancellationToken);
            var fil = new File
            {
                AttachType = "Branch",
                AttachId = id,
                Path = path,
                FileName = file.FileName,
                FileType_Id = type.Id
            };
            await fileRepository.AddAsync(fil, cancellationToken);
            if (fil.Id > 0)
                return Ok(fil);
            else

                return BadRequest();
        }
        [HttpGet("[action]/{id:int}")]
        public async Task<IActionResult> GetByImage(int id)
        {
            var t = await fileRepository.TableNoTracking.FirstOrDefaultAsync(z => z.AttachId == id && z.AttachType == "Branch");
            var fileType = fileTypeRepository.GetById(t.FileType_Id);

            var uploads = System.IO.Path.Combine(hostingEnvironment.WebRootPath, t.Path);

            var b = await System.IO.File.ReadAllBytesAsync(uploads);

            return File(b, fileType.MIME_Type);
        }
        [HttpGet("[action]")]
        public async Task<ApiResult<BranchByImageDTO>> GetUrlImage(int id)
        {

            var branch = branchRepository.GetById(id);
            if (branch == null)
                return NotFound();

            var t = await fileRepository.TableNoTracking.FirstOrDefaultAsync(z => z.AttachId == id && z.AttachType == "Branch");

            if (t == null)
                return NotFound("تصویری یافت نشد");

            var dto = BranchByImageDTO.FromEntity(branch);
            dto.url = t.Path.Replace("\\","/");

            return dto;
        }
        [HttpGet("[action]")]
        public async Task<ApiResult<BranchByImageDTO>> GetBase64Image(int id)
        {

            var branch = branchRepository.GetById(id);
            if (branch == null)
                return NotFound();

            var t = await fileRepository.TableNoTracking.FirstOrDefaultAsync(z => z.AttachId == id && z.AttachType == "Branch");

            if (t == null)
                return NotFound("تصویری یافت نشد");

            //  var fileType = fileTypeRepository.GetById(t.FileType_Id);
            var uploads = System.IO.Path.Combine(hostingEnvironment.WebRootPath, t.Path);
            var b = await System.IO.File.ReadAllBytesAsync(uploads);

            var dto = BranchByImageDTO.FromEntity(branch);
            dto.Content = Convert.ToBase64String(b);

            return dto;
        }
 
        [HttpGet("[action]")]
        public async Task<ApiResult<List<BranchByImageDTO>>> GetAllUrlImage(CancellationToken cancellation)
        {

            var result = await (from b in branchRepository.Entities.Include(z=>z.Contacts)
                                join f in fileRepository.Entities on b.Id equals f.AttachId into l
                                from f in l.DefaultIfEmpty()
                                where f.AttachType == "Branch"
                                select new BranchByImageDTO
                                {
                                    Branch_Code = b.Branch_Code,
                                    Branch_Name = b.Branch_Name,
                                    Id = b.Id,
                                    url = f == null ? string.Empty : f.Path.Replace("\\","/"),
                                    Contacts=b.Contacts.Select(z=>new ContactDTO
                                    {
                                        ContactType= z.ContactType.Value,
                                        Value= z.Value
                                    }).ToList()
                                }).ToListAsync(cancellation);

            return result.ToList();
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