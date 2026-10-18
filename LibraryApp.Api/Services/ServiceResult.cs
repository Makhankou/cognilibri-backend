using System.Diagnostics.CodeAnalysis;

namespace LibraryApp.Api.Services
{
    // Result of an operation that returns nothing on success (e.g. delete).
    public class ServiceResult
    {
        protected ServiceResult(ServiceError? error)
        {
            Error = error;
        }

        public ServiceError? Error { get; }

        [MemberNotNullWhen(false, nameof(Error))]
        public bool IsSuccess => Error is null;

        public static ServiceResult Success() => new(null);

        public static ServiceResult Failure(ServiceError error) => new(error);
    }

    // Result of an operation that returns a value on success.
    public sealed class ServiceResult<T> : ServiceResult
    {
        private ServiceResult(T? value, ServiceError? error) : base(error)
        {
            Value = value;
        }

        public T? Value { get; }

        public static ServiceResult<T> Success(T value) => new(value, null);

        public static new ServiceResult<T> Failure(ServiceError error) => new(default, error);
    }
}
