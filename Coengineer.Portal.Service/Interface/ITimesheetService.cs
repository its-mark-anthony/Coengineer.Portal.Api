using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Service
{
    public interface ITimesheetService
    {
        Task<IEnumerable<TimesheetDto>> GetTimesheets();
    }
}
