namespace TodoList.SharedKernel.DTOs
{
    public class StatsResponse
    {//Statistics for admin dashboard
        public int TotalUsers { get; set; }
        public int TotalTasks { get; set; }
        public Dictionary<string, int> TasksByStatus { get; set; } = new();
    }
}