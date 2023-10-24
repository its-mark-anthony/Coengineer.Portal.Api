namespace Coengineer.Portal.FeatureManagement
{
    public interface IFeatureOperation
    {
        Task<IEnumerable<string>> GetEnabledFeaturesAsync(string email);
    }
}