using Coengineer.Portal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public class TimesheetReportOption : ReportOptionBase<ReportTimesheetRequestDto>, IReportOption
    {
        private readonly IUserService _userService;
        private readonly IProjectService _projectService;

        private readonly Dictionary<string, Func<Task<List<OptionItemDto>>>> _filterOptionsMap;

        public TimesheetReportOption(IServiceProvider serviceProvider)
        {
            _userService = serviceProvider.GetService(typeof(IUserService)) as IUserService;
            _projectService = serviceProvider.GetService(typeof(IProjectService)) as IProjectService;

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
            var users = await _userService.GetUsersAsync(new UsersCriteriaDto());

            return users?.Data?.Select(user => new OptionItemDto()
            {
                Text = user.FullName,
                Value = user.Id
            }).OrderBy(option=> option.Text).ToList();
        }

        private async Task<List<OptionItemDto>> GetProjectOptionsAsync()
        {
            var projects = await _projectService.GetProjectsAsync(new ProjectsCriteriaDto() { ShowAllProjects = true });

            return projects?.Data?.Select(project => new OptionItemDto()
            {
                Text = project.Name,
                Value = project.Id
            }).OrderBy(option => option.Text).ToList();
        }
    }
}
