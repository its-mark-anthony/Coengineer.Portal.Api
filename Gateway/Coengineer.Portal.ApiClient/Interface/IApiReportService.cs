using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiReportService : IApiClientFactoryBase<
        ReportDto, 
        ReportDto, 
        ReportCreateDto, 
        ReportUpdateDto>
    {
    }
}
