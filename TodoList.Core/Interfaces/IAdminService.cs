using TodoList.SharedKernel.DTOs;

namespace TodoList.Core.Interfaces
{
    public interface IAdminService
    {
        Task<PagedResponse<AdminUserResponse>> GetUsersAsync(UserQuery query);
        Task<AdminUserResponse> SetLockAsync(int currentUserId, int userId, LockUserRequest request);
        Task<StatsResponse> GetStatsAsync();
    }
}