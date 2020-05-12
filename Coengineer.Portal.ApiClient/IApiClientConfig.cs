namespace Coengineer.Portal.ApiClient
{
    public interface IApiClientConfig
    {
        string TimesheetUrl { get; }

        string ProjectUrl { get; }

        string TimeoffUrl { get; }

        string AdministrationUrl { get; }
    }
}
