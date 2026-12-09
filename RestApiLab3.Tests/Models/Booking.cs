using System.Text.Json.Serialization;

namespace RestApiLab3.Tests.Models
{
    /// <summary>
    /// Бронювання в API restful-booker.
    /// Назви властивостей збігаються з полями JSON (firstname, totalprice тощо).
    /// </summary>
    public class Booking
    {
        [JsonPropertyName("firstname")]
        public string FirstName { get; set; } = "";

        [JsonPropertyName("lastname")]
        public string LastName { get; set; } = "";

        [JsonPropertyName("totalprice")]
        public int TotalPrice { get; set; }

        [JsonPropertyName("depositpaid")]
        public bool DepositPaid { get; set; }

        [JsonPropertyName("bookingdates")]
        public BookingDates BookingDates { get; set; } = new();

        [JsonPropertyName("additionalneeds")]
        public string? AdditionalNeeds { get; set; }
    }

    public class BookingDates
    {
        [JsonPropertyName("checkin")]
        public string CheckIn { get; set; } = "";

        [JsonPropertyName("checkout")]
        public string CheckOut { get; set; } = "";
    }

    /// <summary>Відповідь на POST /booking: ідентифікатор і створене бронювання.</summary>
    public class CreateBookingResponse
    {
        [JsonPropertyName("bookingid")]
        public int BookingId { get; set; }

        [JsonPropertyName("booking")]
        public Booking Booking { get; set; } = new();
    }

    /// <summary>Елемент списку GET /booking.</summary>
    public class BookingIdItem
    {
        [JsonPropertyName("bookingid")]
        public int BookingId { get; set; }
    }

    /// <summary>Тіло запиту POST /auth.</summary>
    public class AuthRequest
    {
        [JsonPropertyName("username")]
        public string Username { get; set; } = "";

        [JsonPropertyName("password")]
        public string Password { get; set; } = "";
    }

    /// <summary>Відповідь POST /auth: токен або причина відмови.</summary>
    public class AuthResponse
    {
        [JsonPropertyName("token")]
        public string? Token { get; set; }

        [JsonPropertyName("reason")]
        public string? Reason { get; set; }
    }
}
