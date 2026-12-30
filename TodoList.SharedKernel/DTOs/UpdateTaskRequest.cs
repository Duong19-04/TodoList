using System.ComponentModel.DataAnnotations;

namespace TodoList.SharedKernel.DTOs
{
    public class UpdateTaskRequest
    {
        [Required, MaxLength(200)]
        public string Title { get; set; } = "";

        [MaxLength(2000)]
        public string? Description { get; set; }

        [AllowedValues("Low", "Medium", "High")]
        public string Priority { get; set; } = "Medium";

        public DateTime? DueDate { get; set; }

        [Range(1, int.MaxValue)]
        public int RecordVersion { get; set; }
    }
}