using PetProjectCoffe.Middleware;

namespace PetProjectCoffe.Extensions
{
    public static class UserLoggingExtensions
    {
        public static IApplicationBuilder UseUserLogging(this IApplicationBuilder app)
        {
            return app.UseMiddleware<UserLoggingMiddleware>();
        }
    }
}
