using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Timesheet.DataLayer;

namespace Coengineer.Portal.Timesheet.Domain
{
    public class TimesheetEntryService
        : EntityServiceBase<TimesheetDbContext,
            TimesheetEntry,
            TimesheetEntryDto,
            TimesheetEntryDto,
            TimesheetSaveEntryDto,
            TimesheetSaveEntryDto,
            TimesheetsCriteria>, ITimesheetEntryService
    {
        public TimesheetEntryService(TimesheetDbContext context, IMapper mapper)
            : base(context, mapper)
        { }

        public async Task<ServiceCollectionResponse<TaskActualHoursDto>> GetEntryTaskActualHoursAsync(
            DbRequest<TimesheetEntriesCriteria> request)
        {
            var query = new GetTimesheetTaskHoursQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new ErrorBase()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = Resource.GetString(CoreResource.DatabaseIssue)
                };
                return ResponseCollectionError<TaskActualHoursDto>(error);
            }

            return ResponseCollection(Mapper.Map<List<TaskActualHoursDto>>(response.Result), response.TotalCount);
        }
    }
}
