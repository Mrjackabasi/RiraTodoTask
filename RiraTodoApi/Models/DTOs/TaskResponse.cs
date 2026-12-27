namespace RiraTodoApi.Models.DTOs
{
    public record TaskResponse
    (
        Guid Id,
        string Title,
        string? Description,
        bool IsCompleted,
        DateTime DueDate

      );



}
