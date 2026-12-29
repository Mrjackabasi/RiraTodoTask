using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RiraTodoApi.Models.DTOs;
using RiraTodoApi.Services;

namespace RiraTodoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]

    public class TasksController(ITaskService taskService) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType<IReadOnlyList<TaskResponse>>(StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<TaskResponse>>> GetAll(CancellationToken cancellationToken)
        {
            var tasks=await taskService.GetAllAsync(cancellationToken);
            return Ok(tasks);
        }
        [HttpGet("{id:guid}")]
        [ProducesResponseType<TaskResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<TaskResponse>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TaskResponse>>GetById(Guid id,CancellationToken cancellationToken)
        {
            var task=await taskService.GetByIdAsync(id,cancellationToken);
            if (task is null)
                return NotFound(new ProblemDetails
                {
                    Status=StatusCodes.Status404NotFound,
                    Title="Task Not Found",
                    Detail=$"وظیفه ای با شناسه{id}یافت نشد ."

                });
            return Ok(task);
            
        }
        [HttpPost]
        [ProducesResponseType<TaskResponse>(StatusCodes.Status201Created)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TaskResponse>> Create(
        [FromBody] CreateTaskRequest request,
        CancellationToken cancellationToken)
        {
            var created = await taskService.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType<TaskResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TaskResponse>> Update(
        Guid id,
        [FromBody] UpdateTaskRequest request,
        CancellationToken cancellationToken)
        {
            var updated = await taskService.UpdateAsync(id, request, cancellationToken);
            if (updated is null)
                return NotFound(new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Task Not Found",
                    Detail = $"وظیفه‌ای با شناسه {id} یافت نشد."
                });

            return Ok(updated);
        }


        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var deleted = await taskService.DeleteAsync(id, cancellationToken);
            if (!deleted)
                return NotFound(new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Task Not Found",
                    Detail = $"وظیفه‌ای با شناسه {id} یافت نشد."
                });

            return NoContent();
        }
    }

}
