using System.ComponentModel.DataAnnotations;

namespace TodoList.SharedKernel.DTOs
{
    public class RegisterRequest
    {
        [Required, EmailAddress, MaxLength(256)]
        public string Email { get; set; } = "";

        [Required, MaxLength(255)]
        public string FullName { get; set; } = "";

        [Required, MaxLength(100)]
        [RegularExpression(PasswordRules.Pattern, ErrorMessage = PasswordRules.Message)]
        public string Password { get; set; } = "";
    }
}