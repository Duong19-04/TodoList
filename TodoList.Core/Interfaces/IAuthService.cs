using TodoList.SharedKernel.DTOs;

namespace TodoList.Core.Interfaces
{
    public interface IAuthService
    {
        Task<UserInfoResponse> RegisterAsync(RegisterRequest request);
        Task<LoginResponse> LoginAsync(LoginRequest request);
        Task<UserInfoResponse> GetCurrentUserAsync(int userId);
        Task ChangePasswordAsync(int userId, ChangePasswordRequest request);
    }
}