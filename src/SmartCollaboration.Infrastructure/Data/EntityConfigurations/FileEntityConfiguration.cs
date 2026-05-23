using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCollaboration.Domain.Entities;

namespace SmartCollaboration.Infrastructure.Data.EntityConfigurations;

public class FileEntityConfiguration : IEntityTypeConfiguration<FileEntity>
{
    public void Configure(EntityTypeBuilder<FileEntity> builder)
    {
        builder.ToTable("Files");
        builder.HasKey(f => f.Id);

        builder.Property(f => f.FileName).IsRequired().HasMaxLength(255);
        builder.Property(f => f.StoredName).IsRequired().HasMaxLength(255);
        builder.Property(f => f.FilePath).IsRequired().HasMaxLength(500);
        builder.Property(f => f.ContentType).HasMaxLength(100);
        builder.Property(f => f.Extension).HasMaxLength(20);
        builder.Property(f => f.MD5Hash).HasMaxLength(64);

        builder.HasIndex(f => f.FolderId);
        builder.HasIndex(f => f.UploaderId);
        builder.HasIndex(f => f.MD5Hash);

        builder.HasOne(f => f.Folder)
            .WithMany(f => f.Files)
            .HasForeignKey(f => f.FolderId)
            .IsRequired(false);

        builder.HasOne(f => f.Uploader)
            .WithMany()
            .HasForeignKey(f => f.UploaderId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
