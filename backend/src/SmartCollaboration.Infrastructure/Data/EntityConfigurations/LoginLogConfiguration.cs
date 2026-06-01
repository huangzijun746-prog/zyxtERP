using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCollaboration.Domain.Entities;

namespace SmartCollaboration.Infrastructure.Data.EntityConfigurations;

public class LoginLogConfiguration : IEntityTypeConfiguration<LoginLog>
{
    public void Configure(EntityTypeBuilder<LoginLog> builder)
    {
        builder.ToTable("LoginLogs");
        builder.HasKey(l => l.Id);

        builder.Property(l => l.Username).HasMaxLength(50);
        builder.Property(l => l.FailReason).HasMaxLength(200);
        builder.Property(l => l.IpAddress).HasMaxLength(50);
        builder.Property(l => l.UserAgent).HasMaxLength(500);
        builder.Property(l => l.Location).HasMaxLength(100);

        builder.HasIndex(l => l.UserId);
        builder.HasIndex(l => l.CreatedAt).IsDescending();
        builder.HasIndex(l => l.IsSuccess);

        builder.HasOne(l => l.User)
            .WithMany()
            .HasForeignKey(l => l.UserId)
            .IsRequired(false);
    }
}
