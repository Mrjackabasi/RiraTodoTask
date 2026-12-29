using Microsoft.EntityFrameworkCore;
using RiraTodoApi.Data;
using RiraTodoApi.Models.Entities;

namespace RiraTodoApi.Repositories
{
    public class TaskRepository (AppDbContext dbContext): ITaskRepository
    {
      
        public async Task AddAsync(TaskItem task,CancellationToken cancellationToken)
        {
            await dbContext.Tasks.AddAsync(task,cancellationToken);
        }

        public void  Delete(TaskItem task)
        {
            dbContext.Tasks.Remove(task);
        }

        public async Task<List<TaskItem>> GetAllTaskAsync(CancellationToken cancellationToken)
        {
            return await dbContext.Tasks
                .AsNoTracking()
                .OrderBy(t => t.DueDate).
                ToListAsync(cancellationToken);
        }

        public async Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await dbContext.Tasks
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        }

        public async Task<TaskItem?> GetByIdForUpdateAsync(Guid id, CancellationToken cancellationToken)
        {
            return await dbContext.Tasks
                  .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);


        }

        public async Task SaveChangeAsync(CancellationToken cancellationToken)
        {
             await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
