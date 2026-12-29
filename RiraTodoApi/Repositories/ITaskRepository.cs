using RiraTodoApi.Models.Entities;

namespace RiraTodoApi.Repositories
{
    public interface ITaskRepository
    {
        Task<List<TaskItem>> GetAllTaskAsync(CancellationToken cancellationToken);
        Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<TaskItem?> GetByIdForUpdateAsync(Guid id, CancellationToken cancellationToken);
        Task AddAsync(TaskItem task,CancellationToken cancellationToken);
        void Delete(TaskItem task);
        Task SaveChangeAsync(CancellationToken cancellationToken);
    }
}
