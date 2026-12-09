using NUnit.Framework;
using RestApiLab3.Tests.Support;
using TechTalk.SpecFlow;

namespace RestApiLab3.Tests.StepDefinitions
{
    /// <summary>Кроки, спільні для обох API.</summary>
    [Binding]
    public class CommonSteps
    {
        private readonly ApiContext _api;

        public CommonSteps(ApiContext api) => _api = api;

        [Then(@"the response status code should be (-?\d+)")]
        public void ThenTheResponseStatusCodeShouldBe(int expected)
        {
            var response = _api.Response;
            Assert.That((int)response.StatusCode, Is.EqualTo(expected),
                $"Неочікуваний код відповіді для {response.Request.Method} {response.ResponseUri}. " +
                $"Тіло: {Shorten(response.Content)}");
        }

        private static string Shorten(string? text) =>
            text == null ? "<порожньо>" : text.Length <= 300 ? text : text[..300] + "...";
    }
}
