using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public interface IReportOption
    {
        Task ExecuteFilterGroupOptionUpdateAsync(ICollection<ReportFilterGroupDto> filterGroupOptions);
    }
}
