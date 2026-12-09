using System.Text.Json;
using RestSharp;

namespace RestApiLab3.Tests.Support
{
    /// <summary>
    /// Спільний стан одного сценарію. SpecFlow створює новий екземпляр для кожного
    /// сценарію і передає його в конструктори всіх класів кроків (context injection),
    /// тому кроки з різних класів бачать ту саму останню відповідь.
    /// </summary>
    public class ApiContext
    {
        public static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        /// <summary>Остання отримана відповідь API.</summary>
        public RestResponse? LastResponse { get; set; }

        /// <summary>Ідентифікатори бронювань, створених у сценарії (видаляються після нього).</summary>
        public List<int> CreatedBookingIds { get; } = new();

        public RestResponse Response =>
            LastResponse ?? throw new InvalidOperationException("Запит ще не надсилався.");

        /// <summary>Десеріалізує тіло останньої відповіді в тип T.</summary>
        public T Body<T>()
        {
            var content = Response.Content;
            if (string.IsNullOrWhiteSpace(content))
                throw new InvalidOperationException(
                    $"Відповідь не містить тіла. Код: {(int)Response.StatusCode}");

            return JsonSerializer.Deserialize<T>(content, JsonOptions)
                   ?? throw new InvalidOperationException("Не вдалося розібрати JSON: " + content);
        }
    }
}
