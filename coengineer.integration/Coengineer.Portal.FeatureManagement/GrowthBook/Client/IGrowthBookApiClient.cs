using GrowthBook;

namespace Coengineer.Portal.FeatureManagement.GrowthBook
{
    public interface IGrowthBookApiClient
    {
        Task<IDictionary<string, Feature>?> GetFeaturesAsync();
    }
}
