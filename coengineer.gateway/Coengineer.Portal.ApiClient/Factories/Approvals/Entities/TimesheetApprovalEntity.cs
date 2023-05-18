using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    internal class TimesheetApprovalEntity : IApprovalEntity
    {
        private readonly IApiTimesheetService _timesheetService;

        public TimesheetApprovalEntity(IApiTimesheetService timesheetService)
        {
            _timesheetService = timesheetService;
        }

        public async Task<IEnumerable<TEntity>> GetEntitiesAsync<TEntity>(IList<Guid> entityIds)
            where TEntity : EntityBaseDto
        {
            var entityRequest = new TimesheetsCriteriaDto { Ids = new List<Guid>(entityIds) };

            var searchResults = await _timesheetService.GetAllTimesheetsAsync(entityRequest, ApiRequester.Admin);
            return searchResults?.Data as IEnumerable<TEntity>;
        }

        public async Task<bool> ValidateEntryAsync(Guid entityId)
        {
            var timesheet = await _timesheetService.GetTimesheetAsync(entityId, ApiRequester.Admin);
            if (timesheet.Data != null)
            {
                //Validate Project Ids of entries
                var timesheetEntries = timesheet.Data.TimesheetDailies.SelectMany(daily => daily.TimesheetEntries);
                if (timesheetEntries.Any(entry => !entry.TaskId.HasValue || Equals(entry.TaskId, Guid.Empty)))
                    return false;

                //Validate Entries with 0 hours
                if (timesheetEntries.Any(entry => entry.Hours == 0))
                    return false;

                // Validate Entries and timeoffs
                if (!timesheet.Data.TimesheetDailies.IsNullOrEmpty() ||
                    !timesheet.Data.TimeoffRangeDto.IsNullOrEmpty())
                    return true;
            }
            return false;
        }

        public async Task<Guid> GetEntityReferenceId(Guid entityId)
        {
            var timesheet = await _timesheetService.GetTimesheetAsync(entityId, ApiRequester.Admin);
            return timesheet?.Data?.UserId ?? Guid.Empty;
        }
    }
}
