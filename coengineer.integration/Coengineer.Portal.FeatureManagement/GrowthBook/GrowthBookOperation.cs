using Microsoft.Extensions.Logging;
using GrowthBookClient = GrowthBook;

namespace Coengineer.Portal.FeatureManagement.GrowthBook
{
    public class GrowthBookOperation : IFeatureOperation
    {
        private readonly ILogger<GrowthBookOperation> _logger;
        private readonly IGrowthBookApiClient _apiClient;
        private readonly GrowthBookClient.GrowthBook _growthBookRef;

        public GrowthBookOperation(
            ILogger<GrowthBookOperation> logger,
            IGrowthBookApiClient apiClient)
        {
            _logger = logger;
            _apiClient = apiClient;
            _growthBookRef = IntializeSetup();
        }

        public async Task<IEnumerable<string>> GetEnabledFeaturesAsync()
        {
            try
            {
                var features = await _apiClient.GetFeaturesAsync();
                return features?.Select(item => item.Key) ?? new List<string>();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Feature flag error: {ex.Message}");
                return new List<string>();
            }
        }

        private GrowthBookClient.GrowthBook IntializeSetup()
        {
            var context = new GrowthBookClient.Context
            {
                Enabled = true
            };
            return new GrowthBookClient.GrowthBook(context);
        }
    }
}
