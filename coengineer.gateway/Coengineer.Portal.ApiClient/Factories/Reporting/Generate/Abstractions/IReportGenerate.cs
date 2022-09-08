using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IReportGenerate
    {
        Task BuildHeaderAsync();

        Task BuildContentAsync();

        Task BuildFooterAsync();

        ReportDetailsDto GetReportDetails();

        ReportGenerateModel GetReportGenerateModel();

        DataTable GetReportDataTable();

        Task<string> GetReportGenerateHtml();

        IEnumerable<DataTable> GetReportDataTables();

    }
}
