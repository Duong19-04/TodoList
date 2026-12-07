using TodoList.SharedKernel;

namespace TodoList.Core.Entities
{
    public class AppUser : BaseEntityWithId
    {
        public AppUser()
        {
            Tasks = new HashSet<TodoTask>();//hieu chua
        }

        public string Email { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Role { get; set; } = "User";
        public bool IsLocked { get; set; }
        public virtual ICollection<TodoTask> Tasks { get; set; }
    }
}