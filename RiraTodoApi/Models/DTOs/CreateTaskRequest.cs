using System.ComponentModel.DataAnnotations;

namespace RiraTodoApi.Models.DTOs
{
    public class CreateTaskRequest : IValidatableObject
    {
        [Required(ErrorMessage = "عنوان وظیفه الزامی است.")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "عنوان وظیفه باید بین 3 تا 150 کاراکتر باشد.")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "توضیحات نمی‌تواند بیش از 1000 کاراکتر باشد.")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "تاریخ سررسید الزامی است.")]
        public DateTime? DueDate { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (DueDate.HasValue && DueDate.Value.Date < DateTime.UtcNow.Date)
            {
                yield return new ValidationResult(
                    "تاریخ سررسید نمی‌تواند در گذشته باشد.",
                    [nameof(DueDate)]);
            }
        }
    }
}
