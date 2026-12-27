using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata.Ecma335;

namespace RiraTodoApi.Models.DTOs
{
    public class UpdateTaskRequest
    {
        [Required(ErrorMessage ="عنوان وظیفه الزامی است.")]
        [StringLength(150,MinimumLength =3,ErrorMessage ="عنوان وظیفه باید بین 3 تا 150 کاراکتر باشد .")]
        
        public string Title { get; set; }

        [StringLength(1000,ErrorMessage ="توضیحات نمیتواند بیش تر از 1000 کاراکتر باشد.")]
        public string? Description { get; set; }
        public bool IsCompleted { get; set; }

        [Required(ErrorMessage ="تاریخ سررسید الزامی است .")]
        public DateTime DueDate { get; set; }

    }
}
