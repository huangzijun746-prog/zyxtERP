using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCollaboration.Domain.Entities;

namespace SmartCollaboration.Infrastructure.Data.EntityConfigurations;

public class ApprovalRecordConfiguration : IEntityTypeConfiguration<ApprovalRecord>
{
    public void Configure(EntityTypeBuilder<ApprovalRecord> builder)
    {
        builder.ToTable("ApprovalRecords");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Comment).HasMaxLength(500);

        builder.HasIndex(r => r.ApprovalId);

        builder.HasOne(r => r.Approval)
            .WithMany(a => a.Records)
            .HasForeignKey(r => r.ApprovalId);

        builder.HasOne(r => r.Operator)
            .WithMany()
            .HasForeignKey(r => r.OperatorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
