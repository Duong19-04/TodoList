namespace TodoList.SharedKernel.Exceptions
{
    public class AppException(int statusCode, string code, string message,
        IDictionary<string, string[]>? errors = null) : Exception(message)
    {
        public int StatusCode { get; } = statusCode;
        public string Code { get; } = code;
        public IDictionary<string, string[]>? Errors { get; } = errors;
    }
}