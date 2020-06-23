using System;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public interface IReportColumnsService
    {
        Task<ServiceEntityResponse<ReportColumnDto>> DeleteReportColumnAsync(Guid id);
    }
}
