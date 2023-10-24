using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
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

        public async Task<IEnumerable<string>> GetEnabledFeaturesAsync(string email)
        {
            try
            {
                var features = await _apiClient.GetFeaturesAsync();
                return features?
                    .Where(item =>
                    {
                        var defaultValue = item.Value.GetDefaultValue<bool>();

                        if (defaultValue)
                        {
                            return true;
                        }
                        else
                        {
                            foreach(var rule in item.Value.Rules)
                            {
                                if (rule.Condition.HasValues)
                                {
                                    if (rule.Condition.ContainsKey("email"))
                                    {
                                        var conditionResponse = JsonConvert.DeserializeObject<GrowthBookConditionResponse>(rule.Condition.ToString());

                                        List<string>? values = conditionResponse?.Email?.Values;
                                        if (values != null && values.Any())
                                        {
                                            if (values.Contains(email))
                                                return true;
                                        }
                                    }
                                    // Other conditions can supplied here
                                }
                            }
                        }

                        return false;
                    })
                    .Select(item => item.Key) ?? new List<string>();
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

    public class ConditionalObject
    {
        public ConditionalItems? Email { get; set; }
    }

    public class ConditionalItems
    {
        [JsonProperty("$in")]
        public List<string>? Values { get; set; }
    }
}
