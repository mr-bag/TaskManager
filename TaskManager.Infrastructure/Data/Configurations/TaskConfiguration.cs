using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManager.Domain.Models;

namespace TaskManager.Infrastructure.Data.Configurations;

internal sealed class TaskConfiguration : IEntityTypeConfiguration<TaskItem>
{
    public void Configure(EntityTypeBuilder<TaskItem> task)
    {
        task.ToTable("Tasks", t => t.HasComment("Таблица задач"));

        task.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(TaskItem.TitleLimit);

        task.HasIndex(x => new { x.IsDeleted, x.CreatedAt });

        task.HasQueryFilter(x => !x.IsDeleted);
    }
}
