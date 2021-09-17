using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public class TimeoffReportOption : ReportOptionBase<ReportTimeoffRequestDto>, IReportOption
    {
        private readonly IApiUserService _apiUserService;

        private readonly Dictionary<string, Func<Task<List<OptionItemDto>>>> _filterOptionsMap;

        public TimeoffReportOption(IServiceProvider serviceProvider)
        {
            _apiUserService = serviceProvider.GetService(typeof(IApiUserService)) as IApiUserService;

            _filterOptionsMap = new Dictionary<string, Func<Task<List<OptionItemDto>>>>
            {
                { nameof(RequestInstance.UserIds), GetUserOptionsAsync }
            };
        }

        protected override Dictionary<string, Func<Task<List<OptionItemDto>>>> GetOptionDictionary()
        {
            return _filterOptionsMap;
        }

        public async Task ExecuteFilterGroupOptionUpdateAsync(ICollection<ReportFilterGroupDto> filterGroupOptions)
        {
            await UpdateFilterGroupOptionsAsync(filterGroupOptions);
        }

        private async Task<List<OptionItemDto>> GetUserOptionsAsync()
        {
            var users = await _apiUserService.SearchUsersAsync(new UsersCriteria(), ApiRequester.Admin);

            return users?.Data?.Select(user => new OptionItemDto()
            {
                Text = user.FullName,
                Value = user.Id
            }).ToList();
        }
    }
}
