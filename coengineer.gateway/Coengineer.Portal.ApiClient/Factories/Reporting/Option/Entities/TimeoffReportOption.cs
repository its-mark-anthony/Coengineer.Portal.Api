using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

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
                { nameof(RequestInstance.UserIds), GetUserOptionsAsync },
                { nameof(RequestInstance.Types), GetTypeOptionsAsync },
                { nameof(RequestInstance.DayTypes), GetDayTypeOptionsAsync },
                { nameof(RequestInstance.Statuses), GetApprovalStatusOptionsAsync }
            };
        }

        protected override Dictionary<string, Func<Task<List<OptionItemDto>>>> GetOptionDictionary()
        {
            return _filterOptionsMap;
        }

        public async Task ExecuteFilterGroupOptionUpdateAsync(ICollection<ReportFilterDto> filterOptions)
        {
            await UpdateFilterGroupOptionsAsync(filterOptions);
        }

        private async Task<List<OptionItemDto>> GetUserOptionsAsync()
        {
            var users = await _apiUserService.SearchUsersAsync(new UsersCriteriaDto(), ApiRequester.Admin);

            return users?.Data?.Select(user => new OptionItemDto()
            {
                Text = user.FullName,
                Value = user.Id
            }).OrderBy(option => option.Text).ToList();
        }

        private async Task<List<OptionItemDto>> GetTypeOptionsAsync()
        {
            var allEnumValues = CommonUtility.GetEnumValues<TimeoffType>();

            return allEnumValues?.Select(enumValue =>
            {
                return new OptionItemDto()
                {
                    Text = enumValue.ToFormattedString(),
                    Value = enumValue
                };
            }).ToList();
        }

        private async Task<List<OptionItemDto>> GetDayTypeOptionsAsync()
        {
            var allEnumValues = CommonUtility.GetEnumValues<DayType>();

            return allEnumValues?.Select(enumValue =>
            {
                return new OptionItemDto()
                {
                    Text = enumValue.ToFormattedString(),
                    Value = enumValue
                };
            }).ToList();
        }

        private async Task<List<OptionItemDto>> GetApprovalStatusOptionsAsync()
        {
            var allEnumValues = CommonUtility.GetEnumValues<ApprovalStatus>();

            return allEnumValues?.Select(enumValue =>
            {
                return new OptionItemDto()
                {
                    Text = enumValue.ToFormattedString(),
                    Value = enumValue
                };
            }).ToList();
        }
    }
}
