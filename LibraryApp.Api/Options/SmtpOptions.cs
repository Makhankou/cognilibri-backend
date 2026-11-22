using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Api.Options
{
    // The "Smtp" config section: where reminder emails are sent from. Locally a
    // dev SMTP tool (smtp4dev) catches them, without login or TLS.
    public class SmtpOptions
    {
        [Required]
        public string Host { get; set; } = string.Empty;

        [Range(1, 65535)]
        public int Port { get; set; }

        [Required]
        [EmailAddress]
        public string FromAddress { get; set; } = string.Empty;

        public string? UserName { get; set; } = string.Empty;

        // Signs in as FromAddress. Empty locally. Deployed it comes only from the
        // App Setting Smtp__Password, never from an appsettings file.
        public string? Password { get; set; }

        // Real SMTP providers require TLS (usually on port 587).
        public bool EnableSsl { get; set; }
    }
}
