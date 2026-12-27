using System.ComponentModel.DataAnnotations;

namespace RiraTodoApi.Models.DTOs
{
    public class CreateTaskRequest
    {
        [Required(ErrorMessage ="عنوان وظیفه الزامی است ")]
        [StringLength(150,MinimumLength =3,ErrorMessage ="عنوان کاراکتر باید بین 150 تا 3 باشد .")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000,ErrorMessage ="توضیحات نمیتواند بیش از 1000 کاراکتر باشد.")]
        public string?  Description { get; set; }

        [Required(ErrorMessage ="تاریخ سر رسید الزامی است .")]
        public DateTime DueDate  { get; set; }

        public IEnumerable<ValidationResult>validate(ValidationContext validationContext)
        {
           
            if(DueDate.Date<DateTime.UtcNow.Date)
            {
                yield return new ValidationResult("تاریخ سررسید نیمتوانددر گذشته باشد.",[nameof(DueDate)]);
            }
            
        }
        
    }
}
