using Microsoft.EntityFrameworkCore;
using TodoList.Core.Constants;
using TodoList.Core.Entities;
using TodoList.Core.Interfaces;
using TodoList.Infrastructure.Data;
using TodoList.SharedKernel;
using TodoList.SharedKernel.DTOs;
using TodoList.SharedKernel.Exceptions;

namespace TodoList.Infrastructure.Services
{
    public class AdminService(AppDbContext dbContext) : IAdminService
    {
        public async Task<PagedResponse<AdminUserResponse>> GetUsersAsync(UserQuery query)
        {
            var users = dbContext.Users
                .AsNoTracking()
                .Where(u => u.DeleteFlag == ApiConstants.DEFAULT_DELETE_FLG);

            if (!string.IsNullOrWhiteSpace(query.Email))
            {
                var email = query.Email.Trim().ToLowerInvariant();
                users = users.Where(u => u.Email.Contains(email));
            }

            var total = await users.CountAsync().ConfigureAwait(false);

            var items = await users
                .OrderBy(u => u.Id)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync()
                .ConfigureAwait(false);

            return new PagedResponse<AdminUserResponse>
            {
                Total = total,
                Items = items.Select(ToResponse).ToList()
            };
        }

        public async Task<AdminUserResponse> SetLockAsync(int currentUserId, int userId, LockUserRequest request)
        {
            var isLocked = request.IsLocked!.Value;

            if (isLocked && userId == currentUserId)
            {
                throw new AppException(400, "CANNOT_LOCK_SELF", "You cannot lock your own account.");
            }

            var user = await dbContext.Users
                .FirstOrDefaultAsync(u => u.Id == userId && u.DeleteFlag == ApiConstants.DEFAULT_DELETE_FLG)
                .ConfigureAwait(false);

            if (user == null)
            {
                throw new AppException(404, "USER_NOT_FOUND", "User not found.");
            }

            user.IsLocked = isLocked;
            user.UpdateId = currentUserId.ToString();

            try
            {
                await dbContext.SaveChangesAsync().ConfigureAwait(false);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new AppException(409, "CONCURRENCY_CONFLICT",
                    "The user was modified by another request. Try again.");
            }

            return ToResponse(user);
        }

        public async Task<StatsResponse> GetStatsAsync()
        {
            var totalUsers = await dbContext.Users
                .CountAsync(u => u.DeleteFlag == ApiConstants.DEFAULT_DELETE_FLG)
                .ConfigureAwait(false);

            var totalTasks = await dbContext.TodoTasks.CountAsync().ConfigureAwait(false);

            var countByStatus = await dbContext.TodoTasks
                .GroupBy(t => t.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync()
                .ConfigureAwait(false);

            var stats = new StatsResponse
            {
                TotalUsers = totalUsers,
                TotalTasks = totalTasks
            };

            foreach (var status in new[] { TodoStatus.Todo, TodoStatus.InProgress, TodoStatus.Done })
            {
                stats.TasksByStatus[status] = countByStatus.FirstOrDefault(x => x.Status == status)?.Count ?? 0;
            }

            return stats;
        }

        private static AdminUserResponse ToResponse(AppUser user)
        {
            var response = new AdminUserResponse();
            PropertyCopier<AppUser, AdminUserResponse>.Copy(user, response);
            return response;
        }
    }
}