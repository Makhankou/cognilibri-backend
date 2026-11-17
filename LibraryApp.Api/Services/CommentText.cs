namespace LibraryApp.Api.Services
{
    // Comment and review text is plain text. It is cleaned here and escaped when
    // shown (React escapes it in CommentItem). It is never HTML-encoded in the
    // database, or the page would show "&lt;b&gt;".
    public static class CommentText
    {
        // Same as the BookReviews.Comment column and CheckInReservationRequest.Review.
        public const int MaxLength = 1000;

        // Returns null when nothing is left (empty, whitespace or control characters only).
        public static string? Clean(string? raw)
        {
            if (raw is null) return null;

            // One newline style (the frontend shows text with white-space: pre-line).
            var text = raw.Replace("\r\n", "\n").Replace('\r', '\n');

            // Remove control characters (null bytes, backspace, escape codes, etc.),
            // keeping newlines and tabs.
            text = new string(text.Where(c => !char.IsControl(c) || c == '\n' || c == '\t').ToArray());

            text = text.Trim();
            return text.Length == 0 ? null : text;
        }
    }
}
