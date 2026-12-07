using System.ComponentModel.DataAnnotations;

namespace TodoList.SharedKernel.DTOs
{
    public class ChangePasswordRequest
    {
        [Required, MaxLength(100)]
        public string OldPassword { get; set; } = "";

        [Required, MaxLength(100)]
        [RegularExpression(PasswordRules.Pattern, ErrorMessage = PasswordRules.Message)]
        public string NewPassword { get; set; } = "";
    }
}