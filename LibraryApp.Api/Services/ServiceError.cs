namespace LibraryApp.Api.Services
{
    public enum ServiceErrorType
    {
        Validation,
        NotFound,
        Conflict,
        // An outside service the request depends on (e.g. Open Library) failed.
        Unavailable
    }

    public sealed record ServiceError(ServiceErrorType Type, string Title, string Detail);
}
