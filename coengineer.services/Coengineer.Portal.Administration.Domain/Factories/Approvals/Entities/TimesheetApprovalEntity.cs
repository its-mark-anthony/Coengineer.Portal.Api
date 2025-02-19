using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    internal class TimesheetApprovalEntity : IApprovalEntity
    {
        private readonly ITimesheetService _timesheetService;

        public TimesheetApprovalEntity(ITimesheetService timesheetService)
        {
            _timesheetService = timesheetService;
        }

        public async Task<IEnumerable<TEntity>> GetEntitiesAsync<TEntity>(IList<Guid> entityIds, bool showApprovalHistory = true)
            where TEntity : EntityBaseDto
        {
            var entityRequest = new TimesheetsCriteriaDto { Ids = new List<Guid>(entityIds), ShowAllByTenant = true };

            var searchResults = await _timesheetService.GetTimesheetsAsync(entityRequest);
            return searchResults?.Data as IEnumerable<TEntity>;
        }

        public async Task<bool> ValidateEntryAsync(Guid entityId)
        {
            var timesheet = await _timesheetService.GetTimesheetAsync(entityId, new EntityRetrievalOptionDto
            {
                ShowAllByTenant = true,
            });
            if (timesheet.Data != null)
            {
                //Validate Project Ids of entries
                var timesheetEntries = timesheet.Data.TimesheetDailies.SelectMany(daily => daily.TimesheetEntries);
                if (timesheetEntries.Any(entry => !entry.TaskId.HasValue || Equals(entry.TaskId, Guid.Empty)))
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
            var timesheet = await _timesheetService.GetTimesheetAsync(entityId, new EntityRetrievalOptionDto
            {
                ShowAllByTenant = true,
            });
            return timesheet?.Data?.UserId ?? Guid.Empty;
        }

        public async Task<EntityThresholdDto> CheckEntityAutoApproveAsync(Guid entityId)
        {
            return null;
        }
    }
}
