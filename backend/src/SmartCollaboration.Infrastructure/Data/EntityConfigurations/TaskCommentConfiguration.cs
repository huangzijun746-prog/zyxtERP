using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCollaboration.Domain.Entities;

namespace SmartCollaboration.Infrastructure.Data.EntityConfigurations;

public class TaskCommentConfiguration : IEntityTypeConfiguration<TaskComment>
{
    public void Configure(EntityTypeBuilder<TaskComment> builder)
    {
        builder.ToTable("TaskComments");
        builder.HasKey(tc => tc.Id);

        builder.Property(tc => tc.Content).IsRequired().HasMaxLength(1000);

        builder.HasIndex(tc => tc.TaskId);

        builder.HasOne(tc => tc.Task)
            .WithMany(t => t.Comments)
            .HasForeignKey(tc => tc.TaskId);

        builder.HasOne(tc => tc.User)
            .WithMany()
            .HasForeignKey(tc => tc.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(tc => tc.Parent)
            .WithMany(tc => tc.Replies)
            .HasForeignKey(tc => tc.ParentId)
            .IsRequired(false);
    }
}
