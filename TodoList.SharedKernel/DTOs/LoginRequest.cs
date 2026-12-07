using System.ComponentModel.DataAnnotations;

namespace TodoList.SharedKernel.DTOs
{
    public class LoginRequest
    {
        [Required, MaxLength(256)]
        public string Email { get; set; } = "";

        [Required, MaxLength(100)]
        public string Password { get; set; } = "";
    }
}