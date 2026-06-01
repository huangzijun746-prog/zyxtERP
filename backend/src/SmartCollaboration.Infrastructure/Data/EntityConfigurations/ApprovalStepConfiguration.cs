using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCollaboration.Domain.Entities;

namespace SmartCollaboration.Infrastructure.Data.EntityConfigurations;

public class ApprovalStepConfiguration : IEntityTypeConfiguration<ApprovalStep>
{
    public void Configure(EntityTypeBuilder<ApprovalStep> builder)
    {
        builder.ToTable("ApprovalSteps");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Comment).HasMaxLength(500);

        builder.HasIndex(s => s.ApprovalId);
        builder.HasIndex(s => s.ApproverId);

        builder.HasOne(s => s.Approval)
            .WithMany(a => a.Steps)
            .HasForeignKey(s => s.ApprovalId);

        builder.HasOne(s => s.Approver)
            .WithMany()
            .HasForeignKey(s => s.ApproverId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.TransferTo)
            .WithMany()
            .HasForeignKey(s => s.TransferToId)
            .IsRequired(false);
    }
}
