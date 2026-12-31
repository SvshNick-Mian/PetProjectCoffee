using Serilog.Context;
using System.Security.Claims;

namespace PetProjectCoffe.Middleware
{
    public class UserLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        public UserLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            var userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)
              ?? httpContext.User.FindFirstValue("sub")
              ?? "Anonymous";

            using (LogContext.PushProperty("UserId", userId))
            {
                await _next(httpContext);
            }
        }
    }
}
