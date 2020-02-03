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

        public IRepository<FileType> repository { get; private set; }

        public void InitializeData()
        {
            repository.AddRange(new[]
            {
                new FileType{MIME_Type="image/bmp",Extension="bmp"},
                new FileType{MIME_Type="image/bmp",Extension="gif"},
                new FileType{MIME_Type="image/bmp",Extension="jpe"},
                new FileType{MIME_Type="image/bmp",Extension="jpg"},
                new FileType{MIME_Type="image/bmp",Extension="jfif"},
                new FileType{MIME_Type="image/bmp",Extension="svg"},
                new FileType{MIME_Type="image/bmp",Extension="tif"}
            });
        }
    }
}
