using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCollaboration.Domain.Entities;

namespace SmartCollaboration.Infrastructure.Data.EntityConfigurations;

public class MenuConfiguration : IEntityTypeConfiguration<Menu>
{
    public void Configure(EntityTypeBuilder<Menu> builder)
    {
        builder.ToTable("Menus");
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Name).IsRequired().HasMaxLength(50);
        builder.Property(m => m.Path).HasMaxLength(200);
        builder.Property(m => m.Component).HasMaxLength(200);
        builder.Property(m => m.Icon).HasMaxLength(50);
        builder.Property(m => m.Permission).HasMaxLength(100);

        builder.HasIndex(m => m.ParentId);

        builder.HasOne(m => m.Parent)
            .WithMany(m => m.Children)
            .HasForeignKey(m => m.ParentId)
            .IsRequired(false);
    }
}
