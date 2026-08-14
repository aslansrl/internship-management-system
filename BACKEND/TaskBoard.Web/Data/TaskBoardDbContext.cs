using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TaskBoard.Web.Models;

namespace TaskBoard.Web.Data;

public class TaskBoardDbContext(
    DbContextOptions<TaskBoardDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<TaskItem> TaskItems => Set<TaskItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(user => user.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        modelBuilder.Entity<TaskItem>(entity =>
        {
            entity.ToTable("TaskItems");

            entity.HasKey(task => task.Id);

            entity.Property(task => task.Title)
                .IsRequired()
                .HasMaxLength(80);

            entity.Property(task => task.Description)
                .HasMaxLength(500)
                .HasDefaultValue(string.Empty);

            entity.Property(task => task.Priority)
                .IsRequired()
                .HasMaxLength(20)
                .HasDefaultValue("Orta");

            entity.Property(task => task.Status)
                .IsRequired()
                .HasMaxLength(30)
                .HasDefaultValue("Açık");

            entity.Property(task => task.DueDate);

            entity.Property(task => task.Version)
                .IsRequired()
                .HasDefaultValue(1)
                .IsConcurrencyToken();

            entity.Property(task => task.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });
    }
}
