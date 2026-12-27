using Microsoft.EntityFrameworkCore;
using RiraTodoApi.Models.Entities;

namespace RiraTodoApi.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext>options):DbContext(options)

    {
        public DbSet<TaskItem> Tasks => Set<TaskItem>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        }
    }
}
