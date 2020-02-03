using Data.Repositories;
using Entities.FilesUpload;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DataInitializer
{
    public class FileTypeDataInitializer : IDataInitializer
    {
        public FileTypeDataInitializer(IRepository<FileType> repository)
        {
            this.repository = repository;
        }

        public IRepository<FileType> repository { get; set; }

        public void InitializeData()
        {
            repository.AddRange(new[]
            {
                new FileType{MIME_Type="image/bmp",Extension="bmp",Value="Bitmap"},
                new FileType{MIME_Type="image/bmp",Extension="gif",Value="graphic interchange format"},
                new FileType{MIME_Type="image/bmp",Extension="jpe",Value="JPEG image"},
                new FileType{MIME_Type="image/bmp",Extension="jpeg",Value="JPEG image"},
                new FileType{MIME_Type="image/bmp",Extension="jpg",Value="JPEG image"},
                new FileType{MIME_Type="image/bmp",Extension="jfif",Value="JPEG file interchange format"},
                new FileType{MIME_Type="image/bmp",Extension="svg",Value="scalable vector graphic"},
                new FileType{MIME_Type="image/bmp",Extension="tif",Value="TIF image"},
                new FileType{MIME_Type="image/bmp",Extension="tiff",Value="TIF image"}
            });
        }
    }
}
