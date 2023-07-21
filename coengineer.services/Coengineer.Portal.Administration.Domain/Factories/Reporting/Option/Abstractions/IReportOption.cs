using Coengineer.Portal.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IReportOption
    {
        Task ExecuteFilterGroupOptionUpdateAsync(ICollection<ReportFilterDto> reportFilters);
    }
}
