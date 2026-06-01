using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCollaboration.Domain.Entities;

namespace SmartCollaboration.Infrastructure.Data.EntityConfigurations;

public class NoticeScopeConfiguration : IEntityTypeConfiguration<NoticeScope>
{
    public void Configure(EntityTypeBuilder<NoticeScope> builder)
    {
        builder.ToTable("NoticeScopes");
        builder.HasKey(ns => ns.Id);

        builder.HasIndex(ns => ns.NoticeId);

        builder.HasOne(ns => ns.Notice)
            .WithMany(n => n.Scopes)
            .HasForeignKey(ns => ns.NoticeId);
    }
}
