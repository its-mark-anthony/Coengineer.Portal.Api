using Newtonsoft.Json;

namespace Coengineer.Portal.FeatureManagement.GrowthBook
{
    public class GrowthBookConditionResponse
    {
        public GrowthBookConditionsItems? Email { get; set; }
    }

    public class GrowthBookConditionsItems
    {
        [JsonProperty("$in")]
        public List<string>? Values { get; set; }
    }
}
