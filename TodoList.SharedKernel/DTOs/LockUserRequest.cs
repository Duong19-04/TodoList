using System.ComponentModel.DataAnnotations;

namespace TodoList.SharedKernel.DTOs
{
    public class LockUserRequest
    {
        [Required]
        public bool? IsLocked { get; set; }//quên gửi thì bị 400
    }
}