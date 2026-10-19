namespace LibraryApp.Api.Services
{
    public enum ServiceErrorType
    {
        Validation,
        NotFound,
        Conflict
    }

    public sealed record ServiceError(ServiceErrorType Type, string Title, string Detail);
}
