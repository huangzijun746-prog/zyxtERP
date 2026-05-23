using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCollaboration.Domain.Entities;

namespace SmartCollaboration.Infrastructure.Data.EntityConfigurations;

public class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.ToTable("Companies");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
        builder.Property(c => c.ShortName).HasMaxLength(50);
        builder.Property(c => c.Logo).HasMaxLength(500);
        builder.Property(c => c.Address).HasMaxLength(200);
        builder.Property(c => c.ContactPhone).HasMaxLength(20);
        builder.Property(c => c.ContactEmail).HasMaxLength(100);
        builder.Property(c => c.Description).HasMaxLength(500);
    }
}
