using TodoList.SharedKernel.Exceptions;

namespace TodoList.Web.Middleware
{
    public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (AppException ex)
            {
                await ErrorResponseWriter.WriteAsync(context, ex.StatusCode, ex.Code, ex.Message, ex.Errors);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unhandled exception");
                await ErrorResponseWriter.WriteAsync(context, 500, "INTERNAL_ERROR", "Something went wrong.");
            }
        }
    }
}