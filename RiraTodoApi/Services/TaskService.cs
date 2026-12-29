using RiraTodoApi.Models.DTOs;
using RiraTodoApi.Models.Entities;
using RiraTodoApi.Repositories;

namespace RiraTodoApi.Services
{
    public class TaskService(ITaskRepository repository) : ITaskService
    {
        private static TaskResponse MapToResponse(TaskItem task) => new(

            task.Id,
            task.Title,
            task.Description,
            task.IsCompleted,
            task.DueDate
            );
        public async Task<TaskResponse> CreateAsync(CreateTaskRequest request, CancellationToken cancellationToken)
        {
            var task = new TaskItem
            {
                Id = Guid.NewGuid(),
                Title = request.Title.Trim(),
                Description = request.Description?.Trim(),
                IsCompleted = false,
                DueDate = request.DueDate!.Value

            };
            await repository.AddAsync(task, cancellationToken);
            await repository.SaveChangeAsync(cancellationToken);

            return MapToResponse(task);
        }

        public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            var task=await repository.GetByIdForUpdateAsync(id, cancellationToken);
            if (task is null)
                return false;

            repository.Delete(task);
            await repository.SaveChangeAsync(cancellationToken);
            return true;

        }

        public async Task<IReadOnlyList<TaskResponse>> GetAllAsync(CancellationToken cancellationToken)
        {
            var tasks = await repository.GetAllTaskAsync(cancellationToken);
            return tasks.Select(MapToResponse).ToList();
        }

        public async Task<TaskResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            var task=await repository.GetByIdAsync(id, cancellationToken);
            return task is null?null:MapToResponse(task);
        }

        public async Task<TaskResponse?> UpdateAsync(Guid id, UpdateTaskRequest request, CancellationToken cancellationToken)
        {
            var task = await repository.GetByIdForUpdateAsync(id, cancellationToken);
            if(task is null )
                return null;

            task.Title = request.Title.Trim();
            task.Description = request.Description?.Trim();
            task.IsCompleted = request.IsCompleted;
            task.DueDate = request.DueDate!.Value;
            await repository.SaveChangeAsync(cancellationToken);
            return MapToResponse(task);


        }

        
    }
}
