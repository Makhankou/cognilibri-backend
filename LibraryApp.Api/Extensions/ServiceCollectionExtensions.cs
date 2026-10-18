using LibraryApp.Api.Services;

namespace LibraryApp.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<ILocationService, LocationService>();
            // Add the other services here as their controllers are refactored.

            return services;
        }
    }
}
