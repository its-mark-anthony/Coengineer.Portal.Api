namespace Coengineer.Portal.ApiClient
{
    public interface IApiClientConfig
    {
        string TimesheetUrl { get; }

        string ProjectUrl { get; }

        string AdministrationUrl { get; }

        string AccountingUrl { get; }
    }
}
