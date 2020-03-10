using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using System;
using System.Threading.Tasks;

namespace Coengineer.Portal.Timesheet.Service
{
    public interface ITimesheetService : IEntityService
    {
        Task<ServiceCollectionResponse<TimesheetDto>> GetTimesheets(DbRequest request);

        Task<ServiceEntityResponse<TimesheetDetailsDto>> GetTimesheet(Guid id);
    }
}
