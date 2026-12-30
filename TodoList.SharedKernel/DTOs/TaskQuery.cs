using System.ComponentModel.DataAnnotations;

namespace TodoList.SharedKernel.DTOs
{
    public class TaskQuery
    {
        [AllowedValues("Todo", "InProgress", "Done", null)]
        public string? Status { get; set; }

        [AllowedValues("Low", "Medium", "High", null)]
        public string? Priority { get; set; }

        [MaxLength(200)]
        public string? Keyword { get; set; }

        public DateTime? DueFrom { get; set; }
        public DateTime? DueTo { get; set; }

        [AllowedValues("dueDate", "priority", "createdAt")]
        public string SortBy { get; set; } = "createdAt";

        public bool SortDesc { get; set; } = true;

        [Range(1, int.MaxValue)]
        public int Page { get; set; } = 1;

        [Range(1, 100)]
        public int PageSize { get; set; } = 20;
    }
}