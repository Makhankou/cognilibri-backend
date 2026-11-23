using LibraryApp.Api.Options;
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
            services.AddScoped<IDueReminderService, DueReminderService>();
            services.AddScoped<IBookCommentService, BookCommentService>();
            services.AddScoped<IUserSettingsService, UserSettingsService>();
            services.AddHttpClient<IBookLookupService, BookLookupService>();

            services.AddOptions<FrontendOptions>()
                .BindConfiguration("Frontend")
                .ValidateDataAnnotations()
                .ValidateOnStart();

            services.AddOptions<SmtpOptions>()
                .BindConfiguration("Smtp")
                .ValidateDataAnnotations()
                .ValidateOnStart();

            services.AddOptions<OpenLibraryOptions>()
            .BindConfiguration("OpenLibrary")
            .ValidateDataAnnotations()
            .ValidateOnStart();

            return services;
        }
    }
}
