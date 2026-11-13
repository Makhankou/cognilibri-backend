using PdfSharp.Fonts;

namespace LibraryApp.Api.Services;

public sealed class AppFontResolver : IFontResolver
{
    private const string Regular = "LibraryMono#Regular";
    private const string Bold = "LibraryMono#Bold";

    // Called with whatever family name the code asks for ("Courier New", etc.).
    // Every request is mapped to the bundled monospace font.
    public FontResolverInfo? ResolveTypeface(string familyName, bool bold, bool italic)
        => new FontResolverInfo(bold ? Bold : Regular, mustSimulateBold: false, mustSimulateItalic: italic);

    public byte[]? GetFont(string faceName)
    {
        var file = faceName == Bold ? "LiberationMono-Bold.ttf" : "LiberationMono-Regular.ttf";
        return File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "Fonts", file));
    }
}
