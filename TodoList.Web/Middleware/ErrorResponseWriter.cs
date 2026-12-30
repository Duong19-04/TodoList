using System.Text.Json;
using TodoList.SharedKernel.Models;

namespace TodoList.Web.Middleware
{
    public static class ErrorResponseWriter
    {
        public static Task WriteAsync(HttpContext context, int statusCode, string code, string message,
            IDictionary<string, string[]>? errors = null)
        {
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            var body = new ErrorResponse { Code = code, Message = message, Errors = errors };
            return context.Response.WriteAsync(JsonSerializer.Serialize(body, JsonSerializerOptions.Web));
        }
    }
}