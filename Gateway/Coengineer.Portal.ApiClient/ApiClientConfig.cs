namespace Coengineer.Portal.ApiClient
{
    public class ApiClientConfig : IApiClientConfig
    {
        public string TimesheetUrl { get; set; }

        public string ProjectUrl { get; set; }

        public string AdministrationUrl { get; set; }

        public string AccountingUrl { get; set; }
    }
}
