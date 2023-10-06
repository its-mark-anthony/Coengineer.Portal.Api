using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public class TimesheetReportOption : ReportOptionBase<ReportTimesheetRequestDto>, IReportOption
    {
        private readonly IReportOptionUserQuery reportOptionUserQuery;
        private readonly IReportOptionProjectQuery reportOptionProjectQuery;
        private readonly IReportOptionTaskQuery reportOptionTaskQuery;

        private readonly Dictionary<string, Func<Task<List<OptionItemDto>>>> _filterOptionsMap;

        public TimesheetReportOption(IServiceProvider serviceProvider)
        {
            this.reportOptionUserQuery = serviceProvider.GetService(typeof(IReportOptionUserQuery)) as IReportOptionUserQuery;
            this.reportOptionProjectQuery = serviceProvider.GetService(typeof(IReportOptionProjectQuery)) as IReportOptionProjectQuery;
            this.reportOptionTaskQuery = serviceProvider.GetService(typeof(IReportOptionTaskQuery)) as IReportOptionTaskQuery;

            _filterOptionsMap = new Dictionary<string, Func<Task<List<OptionItemDto>>>>
            {
                { nameof(RequestInstance.UserIds), GetUserOptionsAsync },
                { nameof(RequestInstance.ProjectIds), GetProjectOptionsAsync },
                { nameof(RequestInstance.TaskIds), GetTaskOptionsAsync }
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
            var users = await reportOptionUserQuery
                    .GetQuery(new ReportOptionUserCriteria())
                    .ToListAsync();

            return users.Select(user => new OptionItemDto()
            {
                Text = user.FullName,
                Value = user.Id
            }).OrderBy(option=> option.Text).ToList();
        }

        private async Task<List<OptionItemDto>> GetProjectOptionsAsync()
        {
            var projects = await reportOptionProjectQuery
                .GetQuery(new ReportOptionProjectCriteria())
                .ToListAsync();

            return projects.Select(project => new OptionItemDto()
            {
                Text = project.Name,
                Value = project.Id
            }).OrderBy(option => option.Text).ToList();
        }

        private async Task<List<OptionItemDto>> GetTaskOptionsAsync()
        {
            var tasks = await reportOptionTaskQuery
                .GetQuery(new ReportOptionTaskCriteria())
                .ToListAsync();

            return tasks.Select(task => new OptionItemDto()
            {
                Text = task.Name,
                Value = task.Id
            }).OrderBy(option => option.Text).ToList();
        }
    }
}
