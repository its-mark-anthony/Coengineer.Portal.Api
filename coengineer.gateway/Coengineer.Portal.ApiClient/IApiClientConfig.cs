namespace Coengineer.Portal.ApiClient
{
    public interface IApiClientConfig
    {
        string AdministrationUrl { get; }
        string EngineeringUrl { get; set; }
    }
}
