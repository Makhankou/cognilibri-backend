namespace LibraryApp.Api.Extensions
{
    public static class StringExtensions
    {
        // Normalises user-written text so it can be stored and shown as plain text:
        // one newline style (\n), no control characters except \n and \t, trimmed.
        // It does not HTML-encode; the frontend escapes text when it displays it.
        // Returns null when nothing is left (null, empty, whitespace or control characters only).
        public static string? ToPlainText(this string? value)
        {
            if (value is null) return null;

            var text = value.Replace("\r\n", "\n").Replace('\r', '\n');
            text = new string(text.Where(c => !char.IsControl(c) || c == '\n' || c == '\t').ToArray());
            text = text.Trim();

            return text.Length == 0 ? null : text;
        }
    }
}
