using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public class TimesheetOptions : OptionsBase<TimesheetDto>
    {
        private readonly IApiTimesheetService _apiTimesheetService;

        public TimesheetOptions(IApiTimesheetService apiTimesheetService)
        {
            _apiTimesheetService = apiTimesheetService;
        }

        protected override async Task<IEnumerable<OptionItemDto>> GetEntityFilterOptionsAsync(string fieldName, Type reportType)
        {
            return await RetrieveFilterOptionAsync(fieldName, reportType);
        }

        protected async override Task<IEnumerable<TimesheetDto>> GetEntitiesAsync()
        {
            var timesheetsResponse = await _apiTimesheetService.SearchTimesheetsAsync(
                new TimesheetsCriteria(),
                new Paging(),
                ApiRequester.Admin);
            if (!timesheetsResponse.IsSuccessful || timesheetsResponse.Data.IsNullOrEmpty())
                return new List<TimesheetDto>();
            return timesheetsResponse.Data;
        }
    }
}
