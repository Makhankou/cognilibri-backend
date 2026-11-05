using LibraryApp.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApp.Api.Controllers
{
    // Printable QR labels for a book's copies (PSF2F-86). Only admins label copies.
    [Authorize(Policy = "AdminOnly")]
    [Route("api/books/{bookId:int}/qr-labels")]
    public class QrLabelsController : ApiControllerBase
    {
        private readonly IQrLabelService _labels;

        public QrLabelsController(IQrLabelService labels)
        {
            _labels = labels;
        }

        // GET /api/books/5/qr-labels?locationIds=1&locationIds=3
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Get(
            int bookId,
            [FromQuery] int[] locationIds,
            CancellationToken cancellationToken)
        {
            var result = await _labels.CreatePdfAsync(bookId, locationIds, cancellationToken);

            return result.IsSuccess
                ? File(result.Value!, "application/pdf")
                : ToProblem(result.Error);
        }
    }
}
