using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Api.Services
{
    // The "Smtp" config section: where reminder emails are sent from. Locally a
    // dev SMTP tool (e.g. smtp4dev) catches them, so no credentials are needed.
    public class SmtpOptions
    {
        [Required]
        public string Host { get; set; } = string.Empty;

        [Range(1, 65535)]
        public int Port { get; set; }

        [Required]
        [EmailAddress]
        public string FromAddress { get; set; } = string.Empty;
    }
}
