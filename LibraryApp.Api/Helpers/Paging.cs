using LibraryApp.Api.Dtos;
using LibraryApp.Api.Services;

namespace LibraryApp.Api.Helpers
{
    // Shared page/pageSize rules for every paged list, so all of them reject the
    // same requests with the same errors.
    public static class Paging
    {
        private const int MaxPageSize = 100;

        public static ServiceError? Validate(int page, int pageSize)
        {
            if (page < 1 || pageSize < 1 || pageSize > MaxPageSize)
            {
                return new ServiceError(
                    ServiceErrorType.Validation,
                    "Invalid pagination parameters",
                    $"Page must be at least 1 and pageSize must be between 1 and {MaxPageSize}.");
            }

            // Skip() takes an int, so the offset must fit in one.
            if (Offset(page, pageSize) > int.MaxValue)
            {
                return new ServiceError(
                    ServiceErrorType.Validation,
                    "Invalid pagination parameters",
                    "The requested page is too large.");
            }

            return null;
        }

        // Only call after Validate succeeded.
        public static int Skip(int page, int pageSize)
        {
            return (int)Offset(page, pageSize);
        }

        public static PagedResultDto<T> Create<T>(List<T> items, int totalCount, int page, int pageSize)
        {
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            return new PagedResultDto<T>(items, totalCount, page, pageSize, totalPages);
        }

        private static long Offset(int page, int pageSize)
        {
            return ((long)page - 1) * pageSize;
        }
    }
}
