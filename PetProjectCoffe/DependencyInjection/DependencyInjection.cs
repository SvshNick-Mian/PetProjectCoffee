using PetProjectCoffe.Middleware;

namespace PetProjectCoffe.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddWebApi(this IServiceCollection services)
        {
            services.AddControllers();
            services.AddExceptionHandler<GlobalExceptionHandler>();
            services.AddProblemDetails();
            services.AddOpenApi();

            return services;
        }
    }
}
