using System.ComponentModel.DataAnnotations;

namespace TodoList.SharedKernel.DTOs
{
    public class UserQuery
    {
        [MaxLength(256)]
        public string? Email { get; set; }

        [Range(1, int.MaxValue)]
        public int Page { get; set; } = 1;

        [Range(1, 100)]
        public int PageSize { get; set; } = 20;
    }
}