namespace LibraryApp.Api.Services
{
    public interface IQrLabelService
    {
        // A PDF of A4 sheets with one 35 x 35 mm label per copy at the given offices.
        Task<ServiceResult<byte[]>> CreatePdfAsync(
            int bookId,
            IReadOnlyCollection<int> locationIds,
            CancellationToken cancellationToken);
    }
}
