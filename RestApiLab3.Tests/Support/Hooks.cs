using RestApiLab3.Tests.Clients;
using TechTalk.SpecFlow;

namespace RestApiLab3.Tests.Support
{
    /// <summary>
    /// Хуки SpecFlow. Після кожного сценарію видаляє бронювання, які він створив,
    /// щоб тести не залишали «сміття» на спільному сервері.
    /// </summary>
    [Binding]
    public class Hooks
    {
        private readonly ApiContext _api;
        private readonly RestfulBookerClient _booker;

        public Hooks(ApiContext api, RestfulBookerClient booker)
        {
            _api = api;
            _booker = booker;
        }

        [AfterScenario]
        public async Task DeleteCreatedBookings()
        {
            if (_api.CreatedBookingIds.Count == 0) return;

            try
            {
                var token = await _booker.GetAdminTokenAsync();
                foreach (var id in _api.CreatedBookingIds)
                {
                    // Якщо сценарій уже видалив бронювання, API поверне 405 — це не помилка.
                    await _booker.DeleteBookingAsync(id, token);
                }
            }
            catch (Exception ex)
            {
                // Прибирання не повинно «валити» сценарій, який сам пройшов.
                Console.WriteLine("Не вдалося видалити тестові бронювання: " + ex.Message);
            }
        }
    }
}
