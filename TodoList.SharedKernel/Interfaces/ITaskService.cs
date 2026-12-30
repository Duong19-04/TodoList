using TodoList.SharedKernel.DTOs;

namespace TodoList.Core.Interfaces
{
    public interface ITaskService
    {
        Task<TaskResponse> CreateAsync(int userId, CreateTaskRequest request);
        Task<PagedResponse<TaskResponse>> GetListAsync(int userId, TaskQuery query);
        Task<TaskResponse> GetByIdAsync(int userId, int id);
        Task<TaskResponse> UpdateAsync(int userId, int id, UpdateTaskRequest request);
        Task<TaskResponse> UpdateStatusAsync(int userId, int id, UpdateTaskStatusRequest request);
        Task DeleteAsync(int userId, int id);
        Task<List<TaskResponse>> GetOverdueAsync(int userId);
    }
}