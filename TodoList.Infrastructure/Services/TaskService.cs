using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TodoList.Core.Entities;
using TodoList.Core.Interfaces;
using TodoList.Infrastructure.Data;
using TodoList.SharedKernel;
using TodoList.SharedKernel.DTOs;
using TodoList.SharedKernel.Exceptions;
using TodoList.Core.Constants;

namespace TodoList.Infrastructure.Services
{
    public class TaskService(AppDbContext dbContext) : ITaskService
    {
        private static readonly Expression<Func<TodoTask, int>> PriorityRank = t =>
            t.Priority == TodoPriority.High ? 3 :
            t.Priority == TodoPriority.Medium ? 2 : 1;

        public async Task<TaskResponse> CreateAsync(int userId, CreateTaskRequest request)
        {
            if (request.DueDate.HasValue && request.DueDate.Value.Date < DateTime.Today)
            {
                throw ValidationError("DueDate", "DueDate must not be in the past.");
            }

            var task = new TodoTask
            {
                UserId = userId,
                Title = request.Title.Trim(),
                Description = request.Description?.Trim(),
                Status = TodoStatus.Todo,
                Priority = request.Priority,
                DueDate = request.DueDate,
                CreateId = userId.ToString(),
                UpdateId = userId.ToString()
            };

            dbContext.TodoTasks.Add(task);
            await dbContext.SaveChangesAsync().ConfigureAwait(false);

            return ToResponse(task);
        }

        public async Task<TaskResponse> GetByIdAsync(int userId, int id)
        {
            var task = await GetOwnedTaskAsync(userId, id).ConfigureAwait(false);
            return ToResponse(task);
        }

        public async Task<PagedResponse<TaskResponse>> GetListAsync(int userId, TaskQuery query)
        {
            if (query.DueFrom.HasValue && query.DueTo.HasValue && query.DueFrom.Value > query.DueTo.Value)
            {
                throw ValidationError("DueFrom", "DueFrom must not be after DueTo.");
            }

            var tasks = dbContext.TodoTasks
                .AsNoTracking()
                .Where(t => t.UserId == userId);

            if (!string.IsNullOrEmpty(query.Status))
            {
                tasks = tasks.Where(t => t.Status == query.Status);
            }

            if (!string.IsNullOrEmpty(query.Priority))
            {
                tasks = tasks.Where(t => t.Priority == query.Priority);
            }

            if (!string.IsNullOrWhiteSpace(query.Keyword))
            {
                var keyword = query.Keyword.Trim();
                tasks = tasks.Where(t => t.Title.Contains(keyword));
            }

            if (query.DueFrom.HasValue)
            {
                var from = query.DueFrom.Value.Date;
                tasks = tasks.Where(t => t.DueDate >= from);
            }

            if (query.DueTo.HasValue)
            {
                var toExclusive = query.DueTo.Value.Date.AddDays(1);
                tasks = tasks.Where(t => t.DueDate < toExclusive);
            }

            var total = await tasks.CountAsync().ConfigureAwait(false);

            var items = await ApplySort(tasks, query)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync()
                .ConfigureAwait(false);

            return new PagedResponse<TaskResponse>
            {
                Total = total,
                Items = items.Select(ToResponse).ToList()
            };
        }

        public async Task<TaskResponse> UpdateAsync(int userId, int id, UpdateTaskRequest request)
        {
            var task = await GetOwnedTaskAsync(userId, id).ConfigureAwait(false);

            if (task.RecordVersion != request.RecordVersion)
            {
                throw VersionConflict();
            }

            var dueDateChanged = request.DueDate?.Date != task.DueDate?.Date;
            if (dueDateChanged && request.DueDate.HasValue && request.DueDate.Value.Date < DateTime.Today)
            {
                throw ValidationError("DueDate", "DueDate must not be in the past.");
            }

            task.Title = request.Title.Trim();
            task.Description = request.Description?.Trim();
            task.Priority = request.Priority;
            task.DueDate = request.DueDate;
            task.UpdateId = userId.ToString();

            try
            {
                await dbContext.SaveChangesAsync().ConfigureAwait(false);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw VersionConflict();
            }

            return ToResponse(task);
        }

        public Task<TaskResponse> UpdateStatusAsync(int userId, int id, UpdateTaskStatusRequest request) =>
            throw new NotImplementedException();

        public async Task DeleteAsync(int userId, int id)
        {
            var task = await GetOwnedTaskAsync(userId, id).ConfigureAwait(false);

            task.DeleteFlag = ApiConstants.DELETED_FLG;
            task.UpdateId = userId.ToString();

            try
            {
                await dbContext.SaveChangesAsync().ConfigureAwait(false);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw VersionConflict();
            }
        }

        public async Task<List<TaskResponse>> GetOverdueAsync(int userId)
        {
            var today = DateTime.Today;

            var tasks = await dbContext.TodoTasks
                .AsNoTracking()
                .Where(t => t.UserId == userId
                            && t.DueDate != null
                            && t.DueDate < today
                            && t.Status != TodoStatus.Done)
                .OrderBy(t => t.DueDate)
                .ThenBy(t => t.Id)
                .ToListAsync()
                .ConfigureAwait(false);

            return tasks.Select(ToResponse).ToList();
        }

        private async Task<TodoTask> GetOwnedTaskAsync(int userId, int id)
        {
            var task = await dbContext.TodoTasks
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId)
                .ConfigureAwait(false);

            return task ?? throw new AppException(404, "TASK_NOT_FOUND", "Task not found.");
        }

        private static IQueryable<TodoTask> ApplySort(IQueryable<TodoTask> tasks, TaskQuery query)
        {
            IOrderedQueryable<TodoTask> ordered;

            switch (query.SortBy)
            {
                case "dueDate":
                    ordered = tasks.OrderBy(t => t.DueDate == null);
                    ordered = query.SortDesc
                        ? ordered.ThenByDescending(t => t.DueDate)
                        : ordered.ThenBy(t => t.DueDate);
                    break;

                case "priority":
                    ordered = query.SortDesc
                        ? tasks.OrderByDescending(PriorityRank)
                        : tasks.OrderBy(PriorityRank);
                    break;

                default:
                    ordered = query.SortDesc
                        ? tasks.OrderByDescending(t => t.CreateDateTime)
                        : tasks.OrderBy(t => t.CreateDateTime);
                    break;
            }

            return ordered.ThenBy(t => t.Id);
        }

        private static AppException ValidationError(string field, string message) =>
            new(400, "VALIDATION_ERROR", "Invalid data.",
                new Dictionary<string, string[]> { [field] = [message] });
        private static AppException VersionConflict() =>
            new(409, "CONCURRENCY_CONFLICT", "The task was modified by another request. Reload it and try again.");

        private static TaskResponse ToResponse(TodoTask task)
        {
            var response = new TaskResponse();
            PropertyCopier<TodoTask, TaskResponse>.Copy(task, response);
            return response;
        }
    }
}