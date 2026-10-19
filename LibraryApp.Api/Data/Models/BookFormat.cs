using System.Text.Json.Serialization;

namespace LibraryApp.Api.Data.Models
{
    // Sent and received as text ("Paperback"), the same way it is stored.
    [JsonConverter(typeof(JsonStringEnumConverter<BookFormat>))]
    public enum BookFormat
    {
        Paperback,
        Hardcover
    }
}
