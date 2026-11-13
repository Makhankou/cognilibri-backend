using LibraryApp.Api.Services;

namespace LibraryApp.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<ILocationService, LocationService>();
            services.AddScoped<IBookService, BookService>();
            services.AddScoped<IWishlistService, WishlistService>();
            services.AddScoped<IReservationService, ReservationService>();
            services.AddScoped<IQrLabelService, QrLabelService>();

            services.AddOptions<FrontendOptions>()
                .BindConfiguration("Frontend")
                .ValidateDataAnnotations()
                .ValidateOnStart();

            services.AddScoped<IBookCommentService, BookCommentService>();
            services.AddScoped<IUserSettingsService, UserSettingsService>();

            return services;
        }
    }
}
