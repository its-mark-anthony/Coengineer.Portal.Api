using Coengineer.Portal.Models;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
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
