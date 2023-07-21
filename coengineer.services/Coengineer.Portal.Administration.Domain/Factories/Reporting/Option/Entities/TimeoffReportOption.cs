using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public class TimeoffReportOption : ReportOptionBase<ReportTimeoffRequestDto>, IReportOption
    {
        private readonly IUserService _userService;

        private readonly Dictionary<string, Func<Task<List<OptionItemDto>>>> _filterOptionsMap;

        public TimeoffReportOption(IServiceProvider serviceProvider)
        {
            _userService = serviceProvider.GetService(typeof(IUserService)) as IUserService;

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
            var users = await _userService.GetUsersAsync(new UsersCriteriaDto());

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
