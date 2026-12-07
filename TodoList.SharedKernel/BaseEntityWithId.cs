namespace TodoList.SharedKernel
{
    public abstract class BaseEntityWithId : BaseEntity
    {
        public int Id { get; set; }
    }
}