using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.ApiClient
{
    public class TimesheetReportOption : ReportOptionBase<ReportTimesheetRequestDto>, IReportOption
    {
        private readonly IApiUserService _apiUserService;
        private readonly IApiProjectService _apiProjectService;

        private readonly Dictionary<string, Func<Task<List<OptionItemDto>>>> _filterOptionsMap;

        public TimesheetReportOption(IServiceProvider serviceProvider)
        {
            _apiUserService = serviceProvider.GetService(typeof(IApiUserService)) as IApiUserService;
            _apiProjectService = serviceProvider.GetService(typeof(IApiProjectService)) as IApiProjectService;

            _filterOptionsMap = new Dictionary<string, Func<Task<List<OptionItemDto>>>>
            {
                { nameof(RequestInstance.UserIds), GetUserOptionsAsync },
                { nameof(RequestInstance.ProjectIds), GetProjectOptionsAsync }
            };
        }

        protected override Dictionary<string, Func<Task<List<OptionItemDto>>>> GetOptionDictionary()
        {
            return _filterOptionsMap;
        }

        public async Task ExecuteFilterGroupOptionUpdateAsync(ICollection<ReportFilterDto> filters)
        {
            await UpdateFilterGroupOptionsAsync(filters);
        }

        private async Task<List<OptionItemDto>> GetUserOptionsAsync()
        {
            var users = await _apiUserService.SearchUsersAsync(new UsersCriteriaDto(), ApiRequester.Admin);

            return users?.Data?.Select(user => new OptionItemDto()
            {
                Text = user.FullName,
                Value = user.Id
            }).OrderBy(option=> option.Text).ToList();
        }

        private async Task<List<OptionItemDto>> GetProjectOptionsAsync()
        {
            var projects = await _apiProjectService.SearchProjectsAsync(new ProjectsCriteriaDto() { ShowAllProjects = true }, ApiRequester.Admin);

            return projects?.Data?.Select(project => new OptionItemDto()
            {
                Text = project.Name,
                Value = project.Id
            }).OrderBy(option => option.Text).ToList();
        }
    }
}
