using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCollaboration.Domain.Entities;

namespace SmartCollaboration.Infrastructure.Data.EntityConfigurations;

public class NoticeReaderConfiguration : IEntityTypeConfiguration<NoticeReader>
{
    public void Configure(EntityTypeBuilder<NoticeReader> builder)
    {
        builder.ToTable("NoticeReaders");
        builder.HasKey(nr => nr.Id);

        builder.HasIndex(nr => new { nr.NoticeId, nr.UserId }).IsUnique();
        builder.HasIndex(nr => nr.NoticeId);

        builder.HasOne(nr => nr.Notice)
            .WithMany(n => n.Readers)
            .HasForeignKey(nr => nr.NoticeId);

        builder.HasOne(nr => nr.User)
            .WithMany(u => u.NoticeReaders)
            .HasForeignKey(nr => nr.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
