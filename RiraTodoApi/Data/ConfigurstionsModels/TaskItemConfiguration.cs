using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using RiraTodoApi.Models.Entities;

namespace RiraTodoApi.Data.ConfigurstionsModels
{
    public class TaskItemConfiguration:IEntityTypeConfiguration<TaskItem>
    {
        public void Configure(EntityTypeBuilder<TaskItem> builder)
        {
            builder.ToTable("Tasks");
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Title)
                .IsRequired()
                .HasMaxLength(150);
            builder.Property(t => t.IsCompleted).
                IsRequired().
                HasDefaultValue(false);
            builder.Property(t => t.DueDate).
                IsRequired();
        }
    }
}
