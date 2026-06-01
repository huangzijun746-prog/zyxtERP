using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCollaboration.Domain.Entities;

namespace SmartCollaboration.Infrastructure.Data.EntityConfigurations;

public class OperationLogConfiguration : IEntityTypeConfiguration<OperationLog>
{
    public void Configure(EntityTypeBuilder<OperationLog> builder)
    {
        builder.ToTable("OperationLogs");
        builder.HasKey(l => l.Id);

        builder.Property(l => l.Username).HasMaxLength(50);
        builder.Property(l => l.Module).IsRequired().HasMaxLength(50);
        builder.Property(l => l.Action).IsRequired().HasMaxLength(50);
        builder.Property(l => l.Description).HasMaxLength(500);
        builder.Property(l => l.TargetType).HasMaxLength(50);
        builder.Property(l => l.RequestUrl).HasMaxLength(500);
        builder.Property(l => l.RequestMethod).HasMaxLength(10);
        builder.Property(l => l.IpAddress).HasMaxLength(50);
        builder.Property(l => l.UserAgent).HasMaxLength(500);
        builder.Property(l => l.ErrorMessage).HasMaxLength(1000);

        builder.HasIndex(l => l.UserId);
        builder.HasIndex(l => l.Module);
        builder.HasIndex(l => l.Action);
        builder.HasIndex(l => l.CreatedAt).IsDescending();
        builder.HasIndex(l => new { l.TargetType, l.TargetId });

        builder.HasOne(l => l.User)
            .WithMany()
            .HasForeignKey(l => l.UserId)
            .IsRequired(false);
    }
}
