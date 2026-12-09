    using System.Globalization;
using NUnit.Framework;
using RestApiLab3.Tests.Clients;
using RestApiLab3.Tests.Models;
using RestApiLab3.Tests.Support;
using TechTalk.SpecFlow;

namespace RestApiLab3.Tests.StepDefinitions
{
    /// <summary>Кроки для фічі Frankfurter.feature.</summary>
    [Binding]
    public class FrankfurterSteps
    {
        private readonly ApiContext _api;
        private readonly FrankfurterClient _client;

        public FrankfurterSteps(ApiContext api, FrankfurterClient client)
        {
            _api = api;
            _client = client;
        }

        // ---------- When ----------

        [When(@"I request the list of currencies")]
        public async Task WhenIRequestTheListOfCurrencies() =>
            _api.LastResponse = await _client.GetCurrenciesAsync();

        [When(@"I request the latest rates from ""([^""]*)""")]
        public async Task WhenIRequestTheLatestRatesFrom(string from) =>
            _api.LastResponse = await _client.GetLatestAsync(from);

        [When(@"I request the latest rates from ""([^""]*)"" to ""([^""]*)""")]
        public async Task WhenIRequestTheLatestRatesFromTo(string from, string to) =>
            _api.LastResponse = await _client.GetLatestAsync(from, to);

        [When(@"I request the rate from ""([^""]*)"" to ""([^""]*)"" on ""([^""]*)""")]
        public async Task WhenIRequestTheRateOn(string from, string to, string date) =>
            _api.LastResponse = await _client.GetHistoricalAsync(date, from, to);

        [When(@"I convert (-?\d+) ""([^""]*)"" to ""([^""]*)"" on ""([^""]*)""")]
        public async Task WhenIConvert(int amount, string from, string to, string date) =>
            _api.LastResponse = await _client.GetHistoricalAsync(date, from, to, amount);

        [When(@"I request rates from ""([^""]*)"" to ""([^""]*)"" from ""([^""]*)"" to ""([^""]*)""")]
        public async Task WhenIRequestRatesForPeriod(string from, string to, string start, string end) =>
            _api.LastResponse = await _client.GetTimeSeriesAsync(start, end, from, to);

        // ---------- Then: список валют ----------

        [Then(@"the currency ""([^""]*)"" should be named ""([^""]*)""")]
        public void ThenTheCurrencyShouldBeNamed(string code, string name)
        {
            var currencies = _api.Body<Dictionary<string, string>>();
            Assert.That(currencies, Does.ContainKey(code));
            Assert.That(currencies[code], Is.EqualTo(name));
        }

        [Then(@"the currency ""([^""]*)"" should not be in the list")]
        public void ThenTheCurrencyShouldNotBeInTheList(string code) =>
            Assert.That(_api.Body<Dictionary<string, string>>(), Does.Not.ContainKey(code));

        [Then(@"there should be at least (-?\d+) currencies")]
        public void ThenThereShouldBeAtLeastCurrencies(int count) =>
            Assert.That(_api.Body<Dictionary<string, string>>(), Has.Count.GreaterThanOrEqualTo(count));

        // ---------- Then: курси на дату ----------

        [Then(@"the base currency should be ""([^""]*)""")]
        public void ThenTheBaseCurrencyShouldBe(string code) =>
            Assert.That(_api.Body<ExchangeRates>().Base, Is.EqualTo(code));

        [Then(@"the amount should be (-?\d+)")]
        public void ThenTheAmountShouldBe(int amount) =>
            Assert.That(_api.Body<ExchangeRates>().Amount, Is.EqualTo((decimal)amount));

        [Then(@"the rate date should be ""([^""]*)""")]
        public void ThenTheRateDateShouldBe(string date) =>
            Assert.That(_api.Body<ExchangeRates>().Date, Is.EqualTo(date));

        // Регулярний вираз замість {float}, щоб курс одразу читався як decimal без похибок double.
        [Then(@"^the rate for ""([A-Z]{3})"" should be ([0-9]+(?:\.[0-9]+)?)$")]
        public void ThenTheRateShouldBe(string code, string expected)
        {
            var rates = _api.Body<ExchangeRates>().Rates;
            Assert.That(rates, Does.ContainKey(code));
            Assert.That(rates[code], Is.EqualTo(decimal.Parse(expected, CultureInfo.InvariantCulture)));
        }

        [Then(@"the rates should contain ""([^""]*)""")]
        public void ThenTheRatesShouldContain(string code) =>
            Assert.That(_api.Body<ExchangeRates>().Rates, Does.ContainKey(code));

        [Then(@"the rates should not contain ""([^""]*)""")]
        public void ThenTheRatesShouldNotContain(string code) =>
            Assert.That(_api.Body<ExchangeRates>().Rates, Does.Not.ContainKey(code));

        [Then(@"the rates should contain exactly (-?\d+) currencies")]
        public void ThenTheRatesShouldContainExactly(int count) =>
            Assert.That(_api.Body<ExchangeRates>().Rates, Has.Count.EqualTo(count));

        [Then(@"all rates should be positive")]
        public void ThenAllRatesShouldBePositive() =>
            Assert.That(_api.Body<ExchangeRates>().Rates.Values, Is.All.GreaterThan(0m));

        // ---------- Then: часовий ряд ----------

        [Then(@"the period should start on ""([^""]*)""")]
        public void ThenThePeriodShouldStartOn(string date) =>
            Assert.That(_api.Body<ExchangeRatesTimeSeries>().StartDate, Is.EqualTo(date));

        [Then(@"the period should contain (-?\d+) days")]
        public void ThenThePeriodShouldContainDays(int count) =>
            Assert.That(_api.Body<ExchangeRatesTimeSeries>().Rates, Has.Count.EqualTo(count));

        [Then(@"the period should not contain ""([^""]*)""")]
        public void ThenThePeriodShouldNotContain(string date) =>
            Assert.That(_api.Body<ExchangeRatesTimeSeries>().Rates, Does.Not.ContainKey(date));
    }
}
