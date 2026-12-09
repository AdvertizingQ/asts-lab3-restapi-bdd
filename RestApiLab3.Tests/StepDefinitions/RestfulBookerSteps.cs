using NUnit.Framework;
using RestApiLab3.Tests.Clients;
using RestApiLab3.Tests.Models;
using RestApiLab3.Tests.Support;
using TechTalk.SpecFlow;

namespace RestApiLab3.Tests.StepDefinitions
{
    /// <summary>
    /// Кроки для фічі RestfulBooker.feature.
    /// SpecFlow створює один екземпляр класу на сценарій, тому поля зберігають стан
    /// поточного сценарію: бронювання з запиту, його id і токен.
    /// </summary>
    [Binding]
    public class RestfulBookerSteps
    {
        private readonly ApiContext _api;
        private readonly RestfulBookerClient _client;

        private Booking? _requestBooking;
        private int? _bookingId;
        private string? _token;

        public RestfulBookerSteps(ApiContext api, RestfulBookerClient client)
        {
            _api = api;
            _client = client;
        }

        private int BookingId =>
            _bookingId ?? throw new InvalidOperationException("Бронювання ще не створено.");

        // ---------- Given ----------

        [Given(@"the Restful Booker API is available")]
        public async Task GivenTheApiIsAvailable()
        {
            var response = await _client.PingAsync();
            if ((int)response.StatusCode != 201)
                Assert.Inconclusive($"Сервіс restful-booker недоступний (код {(int)response.StatusCode}).");
        }

        [Given(@"I have a booking for ""([^""]*)"" ""([^""]*)"" costing (-?\d+) with deposit paid ""([^""]*)"" from ""([^""]*)"" to ""([^""]*)"" needing ""([^""]*)""")]
        public void GivenIHaveABooking(string firstName, string lastName, int price, string deposit,
            string checkIn, string checkOut, string needs)
        {
            _requestBooking = NewBooking(firstName, lastName, price, bool.Parse(deposit), checkIn, checkOut, needs);
        }

        [Given(@"a booking exists for ""([^""]*)"" ""([^""]*)""")]
        public async Task GivenABookingExistsFor(string firstName, string lastName)
        {
            _requestBooking = NewBooking(firstName, lastName, 200, true, "2027-04-01", "2027-04-05", "Breakfast");
            await CreateAndRememberAsync();
        }

        [Given(@"a booking exists for a guest with a unique last name")]
        public async Task GivenABookingWithUniqueLastName()
        {
            var unique = "Lab3" + Guid.NewGuid().ToString("N")[..8];
            await GivenABookingExistsFor("Bohdana", unique);
        }

        [Given(@"I am authorized as admin")]
        public async Task GivenIAmAuthorizedAsAdmin()
        {
            _token = await _client.GetAdminTokenAsync();
        }

        // ---------- When ----------

        [When(@"I send a ping request")]
        public async Task WhenISendAPingRequest() =>
            _api.LastResponse = await _client.PingAsync();

        [When(@"I request a token with username ""([^""]*)"" and password ""([^""]*)""")]
        public async Task WhenIRequestAToken(string username, string password) =>
            _api.LastResponse = await _client.AuthAsync(username, password);

        [When(@"I create the booking")]
        public async Task WhenICreateTheBooking()
        {
            _api.LastResponse = await _client.CreateBookingAsync(RequestBooking);
        }

        [When(@"I get the booking by its id")]
        public async Task WhenIGetTheBookingByItsId() =>
            _api.LastResponse = await _client.GetBookingAsync(BookingId);

        [When(@"I get the booking with id (-?\d+)")]
        public async Task WhenIGetTheBookingWithId(int id) =>
            _api.LastResponse = await _client.GetBookingAsync(id);

        [When(@"I get all booking ids")]
        public async Task WhenIGetAllBookingIds() =>
            _api.LastResponse = await _client.GetBookingIdsAsync();

        [When(@"I search bookings by the guest's first and last name")]
        public async Task WhenISearchBookingsByName() =>
            _api.LastResponse = await _client.GetBookingIdsAsync(RequestBooking.FirstName, RequestBooking.LastName);

        [When(@"I update the booking with:")]
        public async Task WhenIUpdateTheBookingWith(Table table)
        {
            var values = table.Rows.ToDictionary(r => r["field"], r => r["value"]);
            var booking = NewBooking(
                values["firstname"], values["lastname"], int.Parse(values["totalprice"]),
                bool.Parse(values["depositpaid"]), values["checkin"], values["checkout"],
                values["additionalneeds"]);

            _api.LastResponse = await _client.UpdateBookingAsync(BookingId, booking, _token);
        }

        [When(@"I partially update the booking with first name ""([^""]*)"" and total price (-?\d+)")]
        public async Task WhenIPartiallyUpdateTheBooking(string firstName, int price)
        {
            var fields = new Dictionary<string, object>
            {
                ["firstname"] = firstName,
                ["totalprice"] = price
            };
            _api.LastResponse = await _client.PartialUpdateBookingAsync(BookingId, fields, _token);
        }

        [When(@"I update the booking last name to ""([^""]*)"" without a token")]
        public async Task WhenIUpdateWithoutToken(string lastName)
        {
            var booking = NewBooking(RequestBooking.FirstName, lastName, RequestBooking.TotalPrice,
                RequestBooking.DepositPaid, RequestBooking.BookingDates.CheckIn,
                RequestBooking.BookingDates.CheckOut, RequestBooking.AdditionalNeeds);
            _api.LastResponse = await _client.UpdateBookingAsync(BookingId, booking, token: null);
        }

        [When(@"I delete the booking")]
        public async Task WhenIDeleteTheBooking() =>
            _api.LastResponse = await _client.DeleteBookingAsync(BookingId, _token);

        [When(@"I delete the booking without a token")]
        public async Task WhenIDeleteTheBookingWithoutToken() =>
            _api.LastResponse = await _client.DeleteBookingAsync(BookingId, token: null);

        // ---------- Then ----------

        [Then(@"the auth response should contain a token")]
        public void ThenTheAuthResponseShouldContainAToken()
        {
            var auth = _api.Body<AuthResponse>();
            Assert.That(auth.Token, Is.Not.Null.And.Not.Empty, "Токен не отримано.");
        }

        [Then(@"the auth response reason should be ""([^""]*)""")]
        public void ThenTheAuthResponseReasonShouldBe(string reason)
        {
            var auth = _api.Body<AuthResponse>();
            Assert.Multiple(() =>
            {
                Assert.That(auth.Token, Is.Null, "Токен не мав видаватися.");
                Assert.That(auth.Reason, Is.EqualTo(reason));
            });
        }

        [Then(@"the response should contain a new booking id")]
        public void ThenTheResponseShouldContainANewBookingId()
        {
            var created = _api.Body<CreateBookingResponse>();
            Assert.That(created.BookingId, Is.GreaterThan(0));
            _bookingId = created.BookingId;
            _api.CreatedBookingIds.Add(created.BookingId);
        }

        [Then(@"the created booking should match the request")]
        public void ThenTheCreatedBookingShouldMatchTheRequest()
        {
            var actual = _api.Body<CreateBookingResponse>().Booking;
            AssertBookingsEqual(RequestBooking, actual);
        }

        [Then(@"the booking first name should be ""([^""]*)""")]
        public void ThenTheBookingFirstNameShouldBe(string expected) =>
            Assert.That(_api.Body<Booking>().FirstName, Is.EqualTo(expected));

        [Then(@"the booking last name should be ""([^""]*)""")]
        public void ThenTheBookingLastNameShouldBe(string expected) =>
            Assert.That(_api.Body<Booking>().LastName, Is.EqualTo(expected));

        [Then(@"the booking total price should be (-?\d+)")]
        public void ThenTheBookingTotalPriceShouldBe(int expected) =>
            Assert.That(_api.Body<Booking>().TotalPrice, Is.EqualTo(expected));

        [Then(@"the booking additional needs should be ""([^""]*)""")]
        public void ThenTheBookingAdditionalNeedsShouldBe(string expected) =>
            Assert.That(_api.Body<Booking>().AdditionalNeeds, Is.EqualTo(expected));

        [Then(@"the booking id list should contain the created booking")]
        public void ThenTheBookingIdListShouldContainTheCreatedBooking()
        {
            var ids = _api.Body<List<BookingIdItem>>().Select(b => b.BookingId).ToList();
            Assert.That(ids, Does.Contain(BookingId));
        }

        // ---------- Helpers ----------

        private Booking RequestBooking =>
            _requestBooking ?? throw new InvalidOperationException("Дані бронювання не задано.");

        private async Task CreateAndRememberAsync()
        {
            var response = await _client.CreateBookingAsync(RequestBooking);
            Assert.That((int)response.StatusCode, Is.EqualTo(200),
                "Не вдалося створити бронювання для підготовки сценарію: " + response.Content);

            _api.LastResponse = response;
            ThenTheResponseShouldContainANewBookingId();
        }

        private static Booking NewBooking(string firstName, string lastName, int price, bool deposit,
            string checkIn, string checkOut, string? needs) => new()
        {
            FirstName = firstName,
            LastName = lastName,
            TotalPrice = price,
            DepositPaid = deposit,
            BookingDates = new BookingDates { CheckIn = checkIn, CheckOut = checkOut },
            AdditionalNeeds = needs
        };

        private static void AssertBookingsEqual(Booking expected, Booking actual)
        {
            Assert.Multiple(() =>
            {
                Assert.That(actual.FirstName, Is.EqualTo(expected.FirstName), "firstname");
                Assert.That(actual.LastName, Is.EqualTo(expected.LastName), "lastname");
                Assert.That(actual.TotalPrice, Is.EqualTo(expected.TotalPrice), "totalprice");
                Assert.That(actual.DepositPaid, Is.EqualTo(expected.DepositPaid), "depositpaid");
                Assert.That(actual.BookingDates.CheckIn, Is.EqualTo(expected.BookingDates.CheckIn), "checkin");
                Assert.That(actual.BookingDates.CheckOut, Is.EqualTo(expected.BookingDates.CheckOut), "checkout");
                Assert.That(actual.AdditionalNeeds, Is.EqualTo(expected.AdditionalNeeds), "additionalneeds");
            });
        }
    }
}
