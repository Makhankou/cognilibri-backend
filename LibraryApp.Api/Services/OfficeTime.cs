namespace LibraryApp.Api.Services
{
    // Dates the members see (return dates, "today") are office dates, while the
    // server runs in UTC. The offices are in Lithuania and Poland.
    public static class OfficeTime
    {
        public static readonly TimeZoneInfo Zone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Vilnius");

        public static DateOnly Today()
        {
            return ToDate(DateTimeOffset.UtcNow);
        }

        public static DateOnly ToDate(DateTimeOffset moment)
        {
            return DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(moment, Zone).DateTime);
        }
    }
}
