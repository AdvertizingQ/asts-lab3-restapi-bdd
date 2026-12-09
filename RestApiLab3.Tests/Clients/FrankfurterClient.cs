using RestSharp;

namespace RestApiLab3.Tests.Clients
{
    /// <summary>
    /// Обгортка над RestSharp для Frankfurter API (https://frankfurter.dev) —
    /// курси валют Європейського центрального банку.
    /// Категорія «Currency Exchange» списку public-api-lists. Авторизація не потрібна.
    /// </summary>
    public class FrankfurterClient : IDisposable
    {
        public const string BaseUrl = "https://api.frankfurter.dev/v1/";

        private readonly RestClient _client;

        public FrankfurterClient()
        {
            _client = new RestClient(new RestClientOptions(BaseUrl)
            {
                Timeout = TimeSpan.FromSeconds(30),
                ThrowOnAnyError = false
            });
        }

        /// <summary>GET /currencies — список підтримуваних валют (код → назва).</summary>
        public Task<RestResponse> GetCurrenciesAsync() =>
            _client.ExecuteAsync(new RestRequest("currencies"));

        /// <summary>GET /latest — останні опубліковані курси.</summary>
        public Task<RestResponse> GetLatestAsync(string from, string? to = null) =>
            _client.ExecuteAsync(Rates(new RestRequest("latest"), from, to, amount: null));

        /// <summary>GET /{date} — курси на конкретну дату (yyyy-MM-dd).</summary>
        public Task<RestResponse> GetHistoricalAsync(string date, string from, string? to = null, decimal? amount = null) =>
            _client.ExecuteAsync(Rates(new RestRequest(date), from, to, amount));

        /// <summary>GET /{start}..{end} — курси за період (часовий ряд).</summary>
        public Task<RestResponse> GetTimeSeriesAsync(string start, string end, string from, string? to = null) =>
            _client.ExecuteAsync(Rates(new RestRequest($"{start}..{end}"), from, to, amount: null));

        private static RestRequest Rates(RestRequest request, string from, string? to, decimal? amount)
        {
            request.AddQueryParameter("from", from);
            if (!string.IsNullOrEmpty(to)) request.AddQueryParameter("to", to);
            if (amount.HasValue)
                request.AddQueryParameter("amount",
                    amount.Value.ToString(System.Globalization.CultureInfo.InvariantCulture));
            return request;
        }

        public void Dispose() => _client.Dispose();
    }
}
