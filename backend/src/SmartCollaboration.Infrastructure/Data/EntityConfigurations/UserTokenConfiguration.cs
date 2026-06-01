using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCollaboration.Domain.Entities;

namespace SmartCollaboration.Infrastructure.Data.EntityConfigurations;

public class UserTokenConfiguration : IEntityTypeConfiguration<UserToken>
{
    public void Configure(EntityTypeBuilder<UserToken> builder)
    {
        builder.ToTable("UserTokens");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.RefreshToken).IsRequired().HasMaxLength(500);
        builder.Property(t => t.ReplacedByToken).HasMaxLength(500);
        builder.Property(t => t.DeviceInfo).HasMaxLength(200);

        builder.HasIndex(t => t.UserId);
        builder.HasIndex(t => t.RefreshToken);

        builder.HasOne(t => t.User)
            .WithMany(u => u.Tokens)
            .HasForeignKey(t => t.UserId);
    }
}
