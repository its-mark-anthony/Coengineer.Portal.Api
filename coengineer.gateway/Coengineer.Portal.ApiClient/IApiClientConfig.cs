namespace Coengineer.Portal.ApiClient
{
    public interface IApiClientConfig
    {
        string AdministrationUrl { get; }
        string IcmdUrl { get; set; }
    }
}
