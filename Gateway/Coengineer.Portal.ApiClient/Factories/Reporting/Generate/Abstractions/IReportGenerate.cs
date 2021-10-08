using System.Data;
using System.Threading.Tasks;

namespace Coengineer.Portal.ApiClient
{
    public interface IReportGenerate
    {
        Task BuildHeaderAsync();

        Task BuildContentAsync();

        Task BuildFooterAsync();

        ReportGenerateModel GetReport();

        DataTable GetReportDataTable();
    }
}
