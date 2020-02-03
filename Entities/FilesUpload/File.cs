using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.FilesUpload
{
    public class File:BaseEntity
    {
        public string FileName { get; set; }
        public string Path { get; set; }
         public int FileType_Id { get; set; }
        public virtual FileType FileType { get; set; }
        public string AttachType { get; set; }
        public int AttachId { get; set; }
    }
    public class FileConfiguration : IEntityTypeConfiguration<File>
    {
        public void Configure(EntityTypeBuilder<File> builder)
        {
            builder.Property(t => t.FileName).IsRequired();
            builder.Property(t => t.Path).IsRequired();
            builder.Property(t => t.AttachType).IsRequired();
            builder.Property(t => t.AttachId).IsRequired();
            builder.HasOne(x => x.FileType).WithMany(z => z.Files).HasForeignKey(c => c.FileType_Id);
        }
    }
}
