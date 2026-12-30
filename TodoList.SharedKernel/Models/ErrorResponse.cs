namespace TodoList.SharedKernel.Models
{
    public class ErrorResponse
    {
        public string Code { get; set; } = "";
        public string Message { get; set; } = "";
        public IDictionary<string, string[]>? Errors { get; set; }
    }
}