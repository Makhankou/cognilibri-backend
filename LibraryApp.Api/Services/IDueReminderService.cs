using Hangfire;

namespace LibraryApp.Api.Services
{
    public interface IDueReminderService
    {
        // The daily "book-due-reminders" Hangfire job: emails every member whose
        // loan is due soon, once per loan. Hangfire reads job attributes from this
        // interface method: a manual "Trigger now" waits for a running job instead
        // of sending the same reminders a second time.
        [DisableConcurrentExecution(timeoutInSeconds: 10 * 60)]
        Task SendDueRemindersAsync(CancellationToken cancellationToken);

        Task SendEmail(CancellationToken cancellationToken);
    }
}
