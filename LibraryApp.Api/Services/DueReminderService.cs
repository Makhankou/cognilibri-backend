using System.Data;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using HandlebarsDotNet;
using LibraryApp.Api.Data;
using LibraryApp.Api.Helpers;
using LibraryApp.Api.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Client;

namespace LibraryApp.Api.Services
{
    public class DueReminderService : IDueReminderService
    {
        // A loan due today, tomorrow or the day after gets its reminder.
        private const int DaysBeforeDue = 2;
        private const string Subject = "Your library book is due soon";
        private static readonly string TemplatePath =
            Path.Combine(AppContext.BaseDirectory, "EmailTemplates", "DueReminder.hbs");

        private readonly LibraryAppDbContext _db;
        private readonly SmtpOptions _smtp;
        private readonly ILogger<DueReminderService> _logger;

        public DueReminderService(
            LibraryAppDbContext db,
            IOptions<SmtpOptions> smtp,
            ILogger<DueReminderService> logger)
        {
            _db = db;
            _smtp = smtp.Value;
            _logger = logger;
        }

        public async Task SendEmail(CancellationToken cancellationToken)
        {
            try
            {
                using var smtpClient = new SmtpClient(_smtp.Host, _smtp.Port) { EnableSsl = _smtp.EnableSsl };
                if (!string.IsNullOrEmpty(_smtp.Password))
                {
                    smtpClient.Credentials = new NetworkCredential(_smtp.UserName ?? _smtp.FromAddress, _smtp.Password);
                }

                using var message = new MailMessage(_smtp.FromAddress, "sourcery2026@outlook.com", "Mail subject", "Hello! Test mail")
                {

                    IsBodyHtml = true
                };

                await smtpClient.SendMailAsync(message, cancellationToken);
            }
            catch (Exception ex)
            {
                var i = 0;
                throw ex;
            }

        }


        public async Task SendDueRemindersAsync(CancellationToken cancellationToken)
        {
            var template = await CompileTemplateAsync(cancellationToken);

            var today = OfficeTime.Today();
            var lastDueDate = today.AddDays(DaysBeforeDue);

            // Reservations made before emails were saved have no UserEmail and can't be reminded.
            var loans = await _db.Reservations
                .AsNoTracking()
                .Where(r => r.ReturnedAt == null
                    && r.ReminderSentAt == null
                    && r.UserEmail != null
                    && r.PlannedReturnDate >= today
                    && r.PlannedReturnDate <= lastDueDate)
                .Select(r => new DueLoan(
                    r.Id,
                    r.UserEmail!,
                    r.UserName,
                    r.BookItem.Book.Title,
                    r.BookItem.Location.Name,
                    r.PlannedReturnDate))
                .ToListAsync(cancellationToken);

            using var smtpClient = new SmtpClient(_smtp.Host, _smtp.Port) { EnableSsl = _smtp.EnableSsl };
            if (!string.IsNullOrEmpty(_smtp.Password))
            {
                smtpClient.Credentials = new NetworkCredential(_smtp.UserName ?? _smtp.FromAddress, _smtp.Password);
            }

            var failedCount = 0;

            foreach (var loan in loans)
            {
                try
                {
                    await SendAsync(smtpClient, template, loan, cancellationToken);
                }
                catch (Exception ex) when (ex is SmtpException or FormatException)
                {
                    // One bad address or a short SMTP outage shouldn't stop the other reminders.
                    failedCount++;
                    _logger.LogWarning(ex, "The due reminder for reservation {ReservationId} could not be sent.", loan.Id);
                    continue;
                }

                // Marked one by one, so a retry doesn't send the ones that already went out.
                await _db.Reservations
                    .Where(r => r.Id == loan.Id)
                    .ExecuteUpdateAsync(s => s.SetProperty(r => r.ReminderSentAt, DateTimeOffset.UtcNow),
                        cancellationToken);
            }

            _logger.LogInformation("Sent {SentCount} of {DueCount} due reminders.", loans.Count - failedCount, loans.Count);

            // Failing the job makes Hangfire retry it, and the retry only picks up the unmarked loans.
            if (failedCount > 0)
            {
                throw new InvalidOperationException(
                    $"{failedCount} of {loans.Count} due reminders could not be sent. See the warnings in the log.");
            }
        }

        private async Task<HandlebarsTemplate<object, object>> CompileTemplateAsync(CancellationToken cancellationToken)
        {
            try
            {
                var source = await File.ReadAllTextAsync(TemplatePath, cancellationToken);
                return Handlebars.Compile(source);
            }
            catch (Exception ex) when (ex is IOException or HandlebarsException)
            {
                _logger.LogError(ex, "The due reminder email template {TemplatePath} is missing or invalid.", TemplatePath);
                throw new InvalidOperationException(
                    $"The due reminder email template '{TemplatePath}' is missing or invalid: {ex.Message}", ex);
            }
        }

        private async Task SendAsync(
            SmtpClient smtpClient,
            HandlebarsTemplate<object, object> template,
            DueLoan loan,
            CancellationToken cancellationToken)
        {
            // {{ }} in the template HTML-escapes every value, so names and titles can't inject markup.
            var body = template(new
            {
                MemberName = loan.UserName ?? loan.UserEmail,
                BookTitle = loan.BookTitle,
                DueDate = loan.DueDate.ToString("dddd, d MMMM yyyy", CultureInfo.InvariantCulture),
                LocationName = loan.LocationName
            });

            using var message = new MailMessage(_smtp.FromAddress, loan.UserEmail, Subject, body)
            {
                IsBodyHtml = true
            };

            await smtpClient.SendMailAsync(message, cancellationToken);
        }

        private sealed record DueLoan(
            int Id,
            string UserEmail,
            string? UserName,
            string BookTitle,
            string LocationName,
            DateOnly DueDate);
    }
}
