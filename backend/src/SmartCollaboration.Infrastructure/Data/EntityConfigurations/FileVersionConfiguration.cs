using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCollaboration.Domain.Entities;

namespace SmartCollaboration.Infrastructure.Data.EntityConfigurations;

public class FileVersionConfiguration : IEntityTypeConfiguration<FileVersion>
{
    public void Configure(EntityTypeBuilder<FileVersion> builder)
    {
        builder.ToTable("FileVersions");
        builder.HasKey(fv => fv.Id);

        builder.Property(fv => fv.FilePath).IsRequired().HasMaxLength(500);
        builder.Property(fv => fv.Comment).HasMaxLength(200);

        builder.HasIndex(fv => new { fv.FileId, fv.VersionNumber }).IsUnique();

        builder.HasOne(fv => fv.File)
            .WithMany(f => f.Versions)
            .HasForeignKey(fv => fv.FileId);

        builder.HasOne(fv => fv.Uploader)
            .WithMany()
            .HasForeignKey(fv => fv.UploaderId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
