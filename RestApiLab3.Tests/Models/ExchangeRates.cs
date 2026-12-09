using System.Text.Json.Serialization;

namespace RestApiLab3.Tests.Models
{
    /// <summary>Відповідь /latest і /{date}: курси на одну дату.</summary>
    public class ExchangeRates
    {
        [JsonPropertyName("amount")]
        public decimal Amount { get; set; }

        [JsonPropertyName("base")]
        public string Base { get; set; } = "";

        [JsonPropertyName("date")]
        public string Date { get; set; } = "";

        /// <summary>Код валюти → курс (скільки одиниць валюти за amount базової).</summary>
        [JsonPropertyName("rates")]
        public Dictionary<string, decimal> Rates { get; set; } = new();
    }

    /// <summary>Відповідь /{start}..{end}: курси за кожен робочий день періоду.</summary>
    public class ExchangeRatesTimeSeries
    {
        [JsonPropertyName("amount")]
        public decimal Amount { get; set; }

        [JsonPropertyName("base")]
        public string Base { get; set; } = "";

        [JsonPropertyName("start_date")]
        public string StartDate { get; set; } = "";

        [JsonPropertyName("end_date")]
        public string EndDate { get; set; } = "";

        /// <summary>Дата → (код валюти → курс).</summary>
        [JsonPropertyName("rates")]
        public Dictionary<string, Dictionary<string, decimal>> Rates { get; set; } = new();
    }
}
