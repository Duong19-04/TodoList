namespace TodoList.SharedKernel.DTOs
{
    public class AdminUserResponse
    {
        public int Id { get; set; }
        public string Email { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Role { get; set; } = "";
        public bool IsLocked { get; set; }
        public DateTime CreateDateTime { get; set; }
    }
}