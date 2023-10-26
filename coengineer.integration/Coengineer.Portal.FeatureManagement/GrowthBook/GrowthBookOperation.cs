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
                                        var conditionResponse = GetConditionObjectResponse<ConditionalObject>(rule);
                                        if (conditionResponse != null && conditionResponse.Email != null && conditionResponse.Email.Any())
                                        {
                                            if (conditionResponse.Email.Contains(email)) return true;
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

        private T? GetConditionObjectResponse<T>(GrowthBookClient.FeatureRule rule)
        {
            try
            {
                return JsonConvert.DeserializeObject<T>(rule.Condition.ToString());
            }
            catch
            {
                return default;
            }
        }
    }

    public class ConditionalObject
    {
        public IList<string>? Email { get; set; }
    }
}
