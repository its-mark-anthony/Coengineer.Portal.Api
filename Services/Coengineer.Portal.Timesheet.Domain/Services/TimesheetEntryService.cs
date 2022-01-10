using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Timesheet.DataLayer;

namespace Coengineer.Portal.Timesheet.Domain
{
    public class TimesheetEntryService
        : EntityServiceBase<TimesheetDbContext>, ITimesheetEntryService
    {
        public TimesheetEntryService(
            TimesheetDbContext context,
            IUserContext userContext,
            IMapper mapper)
            : base(context, userContext, mapper)
        { }

        public async Task<Response<List<TaskActualHoursDto>>> GetEntryTaskActualHoursAsync(
            Request<TimesheetEntriesCriteria> request)
        {
            var query = new GetTimesheetTaskHoursQuery(DbContext, request);
            var response = await query.ExecuteQueryAsync();
            if (response.Failed)
            {
                var error = new Error()
                {
                    Code = ErrorCode.DatabaseError,
                    Message = response.ErrorMessage
                };
                return Response<List<TaskActualHoursDto>>.BadRequestError(error);
            }

            var mappedEntities = Mapper.Map<List<TaskActualHoursDto>>(response.Data);
            return Response<List<TaskActualHoursDto>>.Success(mappedEntities, response.TotalCount);
        }
    }
}
