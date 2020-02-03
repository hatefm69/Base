using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.FilesUpload
{
    public class FileType : BaseEntity
    {
        public string Value { get; set; }
        public string MIME_Type { get; set; }
        public string Extension { get; set; }
        public virtual ICollection<File> Files { get; set; }
    }
    public class FileTypeConfiguration : IEntityTypeConfiguration<FileType>
    {
        public void Configure(EntityTypeBuilder<FileType> builder)
        {
            builder.Property(t => t.Value).IsRequired();
            builder.Property(t => t.MIME_Type).IsRequired();
            builder.HasMany(t => t.Files).WithOne(z => z.FileType).HasForeignKey(z => z.FileType_Id);
        }
    }
}
