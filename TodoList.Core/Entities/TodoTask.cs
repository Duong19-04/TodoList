using TodoList.SharedKernel;
namespace TodoList.Core.Entities
{
    public class TodoTask : BaseEntityWithId
    {
        public int UserId {get; set;}
        public string Title { get; set; } = "";
        public string? Description { get; set; }
        public string Status { get; set; } = TodoStatus.Todo;
        public string Priority { get; set; } = TodoPriority.Medium;
        public DateTime? DueDate { get; set; } 
        public DateTime? CompletedAt { get; set; } 
        public virtual AppUser User { get; set; }=null!;

    }
}