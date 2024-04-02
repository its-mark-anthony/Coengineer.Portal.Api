using System.Text.Json;

using Nager.Date;
using Nager.Date.Models;

namespace Coengineer.Portal.PublicDates
{
    public class DateApiClient : IDateApiClient
    {
        private readonly IPublicDatesConfig _config;
        private readonly HttpClient _apiHttpClient;

        public DateApiClient(
            HttpClient httpClient,
            IPublicDatesConfig config)
        {
            _apiHttpClient = httpClient;
            _apiHttpClient.Timeout = TimeSpan.FromMinutes(10);
            _config = config;
        }

        public async Task<List<NagerDateResponse>?> GetPublicHolidays(int year, CountryCode countryCode)
        {
            var response = await _apiHttpClient.GetAsync($"{_config.ApiUrl}/publicholidays/{year}/{countryCode}");
            if (!response.IsSuccessStatusCode) return null;

            var content = await response.Content.ReadAsStringAsync();
            if (Equals(content, null)) return null;

            var result = JsonSerializer.Deserialize<NagerDateResponse[]>(content);

            return result?.ToList();
        }
    }
}
