namespace TodoList.SharedKernel.DTOs
{
    public class LoginResponse
    {
        public string AccessToken { get; set; } = "";
        public DateTime ExpiresAt { get; set; }
    }
}