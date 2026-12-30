using System.ComponentModel.DataAnnotations;

namespace TodoList.SharedKernel.DTOs
{
    public class UpdateTaskStatusRequest
    {
        [Required, AllowedValues("Todo", "InProgress", "Done")]
        public string Status { get; set; } = "";
    }
}