using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
            var timeoffsResponse = await _apiTimeoff.SearchTimeoffRangesAsync(
                new TimeoffRangesCriteria(), 
                ApiRequester.Admin);
            if (!timeoffsResponse.Succeeded || timeoffsResponse.Data.IsNullOrEmpty())
                return new List<TimeoffDto>();
            return timeoffsResponse.Data.SelectMany(range => range.Timeoffs);
        }
    }
}
