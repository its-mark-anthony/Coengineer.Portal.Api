using GrowthBook;
using Newtonsoft.Json;

namespace Coengineer.Portal.FeatureManagement.GrowthBook
{
    public class GrowthBookApiClient : IGrowthBookApiClient
    {
        private readonly IFeatureConfig _config;
        private readonly HttpClient _apiHttpClient;

        public GrowthBookApiClient(
            HttpClient httpClient,
            IFeatureConfig config)
        {
            _apiHttpClient = httpClient;
            _apiHttpClient.Timeout = TimeSpan.FromMinutes(10);
            _config = config;
        }

        public async Task<IDictionary<string, Feature>?> GetFeaturesAsync()
        {
            var response = await _apiHttpClient.GetAsync(_config.ApiUrl);
            if (!response.IsSuccessStatusCode) return null;

            var content = await response.Content.ReadAsStringAsync();
            if (Equals(content, null)) return null;

            var data = JsonConvert.DeserializeObject<GrowthBookFeatureResponse>(content);
            return data?.Features;
        }
    }
}
