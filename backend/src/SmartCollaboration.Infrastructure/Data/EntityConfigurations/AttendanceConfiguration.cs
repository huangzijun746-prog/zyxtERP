using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCollaboration.Domain.Entities;

namespace SmartCollaboration.Infrastructure.Data.EntityConfigurations;

public class AttendanceConfiguration : IEntityTypeConfiguration<Attendance>
{
    public void Configure(EntityTypeBuilder<Attendance> builder)
    {
        builder.ToTable("Attendances");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.CheckInLocation).HasMaxLength(200);
        builder.Property(a => a.CheckOutLocation).HasMaxLength(200);
        builder.Property(a => a.CheckInIp).HasMaxLength(50);
        builder.Property(a => a.Remark).HasMaxLength(500);

        builder.HasIndex(a => new { a.EmployeeId, a.CheckInTime }).IsDescending(false, true);
        builder.HasIndex(a => a.CheckInTime).IsDescending();

        builder.HasOne(a => a.Employee)
            .WithMany()
            .HasForeignKey(a => a.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
