namespace Coengineer.Portal.ApiClient
{
    public interface IApiClientConfig
    {
        string AdministrationUrl { get; }
        string EngineeringDbUrl { get; set; }
    }
}
