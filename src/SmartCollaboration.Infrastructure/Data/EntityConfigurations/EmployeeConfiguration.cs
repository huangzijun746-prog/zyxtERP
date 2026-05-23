using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCollaboration.Domain.Entities;

namespace SmartCollaboration.Infrastructure.Data.EntityConfigurations;

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("Employees");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.EmployeeNo).IsRequired().HasMaxLength(30);
        builder.Property(e => e.Name).IsRequired().HasMaxLength(50);
        builder.Property(e => e.IdCard).HasMaxLength(18);
        builder.Property(e => e.Phone).HasMaxLength(20);
        builder.Property(e => e.Email).HasMaxLength(100);
        builder.Property(e => e.Avatar).HasMaxLength(500);
        builder.Property(e => e.Position).HasMaxLength(50);
        builder.Property(e => e.Education).HasMaxLength(20);
        builder.Property(e => e.EmergencyContact).HasMaxLength(50);
        builder.Property(e => e.EmergencyPhone).HasMaxLength(20);

        builder.HasIndex(e => e.EmployeeNo).IsUnique().HasFilter("IsDeleted = 0");
        builder.HasIndex(e => e.DepartmentId);
        builder.HasIndex(e => e.Status);
        builder.HasIndex(e => e.Name);

        builder.HasOne(e => e.Department)
            .WithMany(d => d.Employees)
            .HasForeignKey(e => e.DepartmentId);
    }
}
