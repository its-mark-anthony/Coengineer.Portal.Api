using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public class TimeoffOptions : OptionsBase<TimeoffDto>
    {
        private readonly IApiTimeoffService _apiTimeoff;

        public TimeoffOptions(IApiTimeoffService apiTimeoffService)
        {
            _apiTimeoff = apiTimeoffService;
        }

        protected override async Task<IEnumerable<OptionItemDto>> GetEntityFilterOptionsAsync(string fieldName, Type reportType)
        {
            return await RetrieveFilterOptionAsync(fieldName, reportType);
        }

        protected async override Task<IEnumerable<TimeoffDto>> GetEntitiesAsync()
        {
            var timeoffsResponse = await _apiTimeoff.SearchEntitiesAsync(
                new TimeoffsCriteria(), 
                new Paging(),
                ApiRequester.Admin);
            if (!timeoffsResponse.IsSuccessful || timeoffsResponse.Data.IsNullOrEmpty())
                return new List<TimeoffDto>();
            return timeoffsResponse.Data;
        }
    }
}
