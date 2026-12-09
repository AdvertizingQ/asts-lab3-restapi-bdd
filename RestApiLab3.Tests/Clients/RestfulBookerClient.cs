using RestApiLab3.Tests.Models;
using RestSharp;

namespace RestApiLab3.Tests.Clients
{
    /// <summary>
    /// Обгортка над RestSharp для API https://restful-booker.herokuapp.com.
    /// Кожен метод відповідає одній операції API і повертає «сиру» відповідь,
    /// щоб кроки тестів могли перевірити і код статусу, і тіло.
    /// </summary>
    public class RestfulBookerClient : IDisposable
    {
        public const string BaseUrl = "https://restful-booker.herokuapp.com";
        public const string AdminUser = "admin";
        public const string AdminPassword = "password123";

        private readonly RestClient _client;

        public RestfulBookerClient()
        {
            var options = new RestClientOptions(BaseUrl)
            {
                Timeout = TimeSpan.FromSeconds(30),
                // Безкоштовний хостинг інколи «прокидається» довго, тому помилки не кидаються,
                // а повертаються у відповіді для перевірки в тестах.
                ThrowOnAnyError = false
            };
            _client = new RestClient(options);
        }

        /// <summary>GET /ping — перевірка доступності сервісу (очікується 201).</summary>
        public Task<RestResponse> PingAsync() =>
            _client.ExecuteAsync(new RestRequest("ping", Method.Get));

        /// <summary>POST /auth — отримання токена.</summary>
        public Task<RestResponse> AuthAsync(string username, string password)
        {
            var request = Json("auth", Method.Post)
                .AddJsonBody(new AuthRequest { Username = username, Password = password });
            return _client.ExecuteAsync(request);
        }

        /// <summary>Отримує токен адміністратора або кидає виняток.</summary>
        public async Task<string> GetAdminTokenAsync()
        {
            var response = await AuthAsync(AdminUser, AdminPassword);
            var auth = System.Text.Json.JsonSerializer.Deserialize<AuthResponse>(
                response.Content ?? "{}");
            return auth?.Token
                   ?? throw new InvalidOperationException("Не вдалося отримати токен: " + response.Content);
        }

        /// <summary>GET /booking з необов'язковими фільтрами за ім'ям і прізвищем.</summary>
        public Task<RestResponse> GetBookingIdsAsync(string? firstName = null, string? lastName = null)
        {
            var request = Json("booking", Method.Get);
            if (firstName != null) request.AddQueryParameter("firstname", firstName);
            if (lastName != null) request.AddQueryParameter("lastname", lastName);
            return _client.ExecuteAsync(request);
        }

        /// <summary>GET /booking/{id} — Read.</summary>
        public Task<RestResponse> GetBookingAsync(int id) =>
            _client.ExecuteAsync(Json("booking/{id}", Method.Get).AddUrlSegment("id", id));

        /// <summary>POST /booking — Create.</summary>
        public Task<RestResponse> CreateBookingAsync(Booking booking) =>
            _client.ExecuteAsync(Json("booking", Method.Post).AddJsonBody(booking));

        /// <summary>PUT /booking/{id} — повне оновлення (Update).</summary>
        public Task<RestResponse> UpdateBookingAsync(int id, Booking booking, string? token)
        {
            var request = Json("booking/{id}", Method.Put)
                .AddUrlSegment("id", id)
                .AddJsonBody(booking);
            return _client.ExecuteAsync(WithToken(request, token));
        }

        /// <summary>PATCH /booking/{id} — часткове оновлення.</summary>
        public Task<RestResponse> PartialUpdateBookingAsync(int id, IDictionary<string, object> fields, string? token)
        {
            var request = Json("booking/{id}", Method.Patch)
                .AddUrlSegment("id", id)
                .AddJsonBody(fields);
            return _client.ExecuteAsync(WithToken(request, token));
        }

        /// <summary>DELETE /booking/{id} — Delete (API повертає 201 Created).</summary>
        public Task<RestResponse> DeleteBookingAsync(int id, string? token)
        {
            var request = new RestRequest("booking/{id}", Method.Delete).AddUrlSegment("id", id);
            return _client.ExecuteAsync(WithToken(request, token));
        }

        /// <summary>Запит, що надсилає і приймає JSON. Без Accept API повертає 418.</summary>
        private static RestRequest Json(string resource, Method method) =>
            new RestRequest(resource, method)
                .AddHeader("Accept", "application/json");

        /// <summary>Токен передається в cookie «token», як вимагає документація API.</summary>
        private static RestRequest WithToken(RestRequest request, string? token)
        {
            if (!string.IsNullOrEmpty(token))
                request.AddCookie("token", token, "/", new Uri(BaseUrl).Host);
            return request;
        }

        public void Dispose() => _client.Dispose();
    }
}
