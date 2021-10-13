using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;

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
            var entityRequest = new TimesheetsCriteria();
            entityRequest.Ids = entityIds;

            var searchResults = await _timesheetService.GetAllTimesheetsAsync(entityRequest, ApiRequester.Admin);
            return searchResults?.Data as IEnumerable<TEntity>;
        }
    }
}
