using LibraryApp.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Pdf;
using QRCoder;

namespace LibraryApp.Api.Services
{
    // Lengths are in mm, from the design's A4 label sheet (PSF2F-86). PDFsharp draws in
    // points, so every length goes through Mm() at the point where it is drawn.
    public class QrLabelService : IQrLabelService
    {
        private const double PageWidth = 210;
        private const double PageHeight = 297;
        private const double LabelSize = 35;
        private const double SideMargin = 12.5;
        private const double TopMargin = 5;
        private const double ColumnGap = 2.5;
        private const double RowGap = 1;
        private const int Columns = 5;
        private const int Rows = 8;

        // The ticket asks for at least 2 mm of white around the code (the quiet zone),
        // which phone cameras need to find it.
        private const double QrSize = 18;
        private const double QrTop = 2.5;
        private const double QrBottomGap = 2;

        private const double TextPadding = 1.5;
        private const double CodeHeight = 3.8;
        private const double OfficeHeight = 3;
        private const double CodeFontSize = 9;
        private const double OfficeFontSize = 7;
        private const double TitleFontSize = 6;
        private const double BorderWidth = 0.2;

        private static readonly XPen BorderPen = new(XColor.FromArgb(200, 200, 200), Mm(BorderWidth));

        private readonly LibraryAppDbContext _db;
        private readonly string _frontendBaseUrl;

        static QrLabelService()
        {
            // The App Service runs on Windows, so PDFsharp can use its Arial and Courier New.
            // On Linux this would need a font resolver with bundled font files instead.
            GlobalFontSettings.UseWindowsFontsUnderWindows = true;
        }

        public QrLabelService(LibraryAppDbContext db, IOptions<FrontendOptions> frontend)
        {
            _db = db;
            _frontendBaseUrl = frontend.Value.BaseUrl.TrimEnd('/');
        }

        public async Task<ServiceResult<byte[]>> CreatePdfAsync(
            int bookId,
            IReadOnlyCollection<int> locationIds,
            CancellationToken cancellationToken)
        {
            if (locationIds.Count == 0)
            {
                return Invalid("Select at least one office.");
            }

            var title = await _db.Books
                .AsNoTracking()
                .Where(b => b.Id == bookId)
                .Select(b => b.Title)
                .FirstOrDefaultAsync(cancellationToken);

            if (title is null)
            {
                return ServiceResult<byte[]>.Failure(new ServiceError(
                    ServiceErrorType.NotFound,
                    "Book not found",
                    $"No book with id {bookId} exists."));
            }

            // Every copy gets a label, also the borrowed ones: it is stuck on once.
            var copies = await _db.BookItems
                .AsNoTracking()
                .Where(i => i.BookId == bookId
                    && locationIds.Contains(i.LocationId)
                    && !i.Location.IsDeleted)
                .OrderBy(i => i.Location.Name)
                .ThenBy(i => i.ItemCode)
                .Select(i => new LabelCopy(ItemCode.Format(i.ItemCode), i.Location.Name))
                .ToListAsync(cancellationToken);

            if (copies.Count == 0)
            {
                return Invalid("The selected offices have no copies of this book.");
            }

            return ServiceResult<byte[]>.Success(RenderPdf(bookId, title, copies));
        }

        private byte[] RenderPdf(int bookId, string title, List<LabelCopy> copies)
        {
            using var document = new PdfDocument();
            using var qrGenerator = new QRCodeGenerator();
            var fonts = new LabelFonts(
                new XFont("Courier New", CodeFontSize, XFontStyleEx.Bold),
                new XFont("Arial", OfficeFontSize, XFontStyleEx.Bold),
                new XFont("Arial", TitleFontSize, XFontStyleEx.Regular));

            foreach (var pageCopies in copies.Chunk(Columns * Rows))
            {
                var page = document.AddPage();
                page.Width = XUnit.FromMillimeter(PageWidth);
                page.Height = XUnit.FromMillimeter(PageHeight);
                using var gfx = XGraphics.FromPdfPage(page);

                for (var slot = 0; slot < pageCopies.Length; slot++)
                {
                    var left = SideMargin + slot % Columns * (LabelSize + ColumnGap);
                    var top = TopMargin + slot / Columns * (LabelSize + RowGap);
                    var copy = pageCopies[slot];
                    // The page that opens when a phone scans the label (a separate story).
                    var url = $"{_frontendBaseUrl}/books/{bookId}/items/by-code/{copy.Code}";

                    gfx.DrawRectangle(BorderPen, Mm(left), Mm(top), Mm(LabelSize), Mm(LabelSize));
                    DrawQrCode(
                        gfx,
                        qrGenerator.CreateQrCode(url, QRCodeGenerator.ECCLevel.M),
                        left + (LabelSize - QrSize) / 2,
                        top + QrTop);
                    DrawLabelText(gfx, left, top, copy, title, fonts);
                }
            }

            using var stream = new MemoryStream();
            document.Save(stream);
            return stream.ToArray();
        }

        // QRCoder's matrix includes its own 4-module quiet zone. It is skipped here, because
        // the label's white space around the code is the quiet zone, at a fixed size in mm.
        private static void DrawQrCode(XGraphics gfx, QRCodeData qr, double left, double top)
        {
            var modules = 17 + 4 * qr.Version;
            var offset = (qr.ModuleMatrix.Count - modules) / 2;
            var moduleSize = QrSize / modules;

            for (var row = 0; row < modules; row++)
            {
                var bits = qr.ModuleMatrix[row + offset];
                var column = 0;

                while (column < modules)
                {
                    if (!bits[column + offset])
                    {
                        column++;
                        continue;
                    }

                    // One rectangle per run of dark modules, so PDF viewers show no thin
                    // white seams between neighbouring modules.
                    var start = column;
                    while (column < modules && bits[column + offset])
                    {
                        column++;
                    }

                    gfx.DrawRectangle(
                        XBrushes.Black,
                        Mm(left + start * moduleSize),
                        Mm(top + row * moduleSize),
                        Mm((column - start) * moduleSize),
                        Mm(moduleSize));
                }
            }
        }

        private static void DrawLabelText(
            XGraphics gfx,
            double left,
            double top,
            LabelCopy copy,
            string title,
            LabelFonts fonts)
        {
            var textLeft = left + TextPadding;
            var textWidth = LabelSize - 2 * TextPadding;
            var codeTop = top + QrTop + QrSize + QrBottomGap;
            var officeTop = codeTop + CodeHeight;
            var titleTop = officeTop + OfficeHeight;

            gfx.DrawString(copy.Code, fonts.Code, XBrushes.Black,
                new XRect(Mm(textLeft), Mm(codeTop), Mm(textWidth), Mm(CodeHeight)), XStringFormats.TopCenter);
            gfx.DrawString(FitToWidth(gfx, copy.LocationName, fonts.Office, Mm(textWidth)), fonts.Office, XBrushes.Black,
                new XRect(Mm(textLeft), Mm(officeTop), Mm(textWidth), Mm(OfficeHeight)), XStringFormats.TopCenter);
            gfx.DrawString(FitToWidth(gfx, title, fonts.Title, Mm(textWidth)), fonts.Title, XBrushes.DimGray,
                new XRect(Mm(textLeft), Mm(titleTop), Mm(textWidth), Mm(OfficeHeight)), XStringFormats.TopCenter);
        }

        // A long title is cut and ends with "…", as in the design.
        private static string FitToWidth(XGraphics gfx, string text, XFont font, double width)
        {
            if (gfx.MeasureString(text, font).Width <= width)
            {
                return text;
            }

            var cut = text;
            while (cut.Length > 0 && gfx.MeasureString(cut + "…", font).Width > width)
            {
                cut = cut[..^1];
            }

            return cut.TrimEnd() + "…";
        }

        private static double Mm(double millimetres)
        {
            return XUnit.FromMillimeter(millimetres).Point;
        }

        private static ServiceResult<byte[]> Invalid(string detail)
        {
            return ServiceResult<byte[]>.Failure(new ServiceError(ServiceErrorType.Validation, "Invalid offices", detail));
        }

        // Code is in display format ("K7M-2X9R"), the form printed and put in the URL.
        private sealed record LabelCopy(string Code, string LocationName);

        private sealed record LabelFonts(XFont Code, XFont Office, XFont Title);
    }
}
