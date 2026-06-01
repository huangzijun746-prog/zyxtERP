using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCollaboration.Domain.Entities;

namespace SmartCollaboration.Infrastructure.Data.EntityConfigurations;

public class NoticeConfiguration : IEntityTypeConfiguration<Notice>
{
    public void Configure(EntityTypeBuilder<Notice> builder)
    {
        builder.ToTable("Notices");
        builder.HasKey(n => n.Id);

        builder.Property(n => n.Title).IsRequired().HasMaxLength(200);
        builder.Property(n => n.Content).IsRequired();
        builder.Property(n => n.Summary).HasMaxLength(500);

        builder.HasIndex(n => n.PublisherId);
        builder.HasIndex(n => n.Type);
        builder.HasIndex(n => n.IsTop).HasFilter("IsTop = 1");
        builder.HasIndex(n => n.PublishedAt).HasFilter("PublishedAt IS NOT NULL");

        builder.HasOne(n => n.Publisher)
            .WithMany()
            .HasForeignKey(n => n.PublisherId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
