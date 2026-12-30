namespace TodoList.SharedKernel.DTOs
{
    public class PagedResponse<T>
    {
        public int Total { get; set; }
        public List<T> Items { get; set; } = new();
    }
}