using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiReportService : IApiClientFactoryBase<
        ReportDto, 
        ReportDetailsDto, 
        ReportCreateDto, 
        ReportUpdateDto>
    {
    }
}
