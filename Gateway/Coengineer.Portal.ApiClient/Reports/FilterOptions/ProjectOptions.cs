using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public class ProjectOptions : OptionsBase<ProjectDto>
    {
        private readonly IApiProjectService _apiProjectService;

        public ProjectOptions(IApiProjectService apiProjectService)
        {
            _apiProjectService = apiProjectService;
        }

        protected override async Task<IEnumerable<OptionItemDto>> GetEntityFilterOptionsAsync(string fieldName, Type reportType)
        {
            if (fieldName.Equals("projectName"))
                return await RetrieveFilterOptionAsync(nameof(ProjectDto.Name), reportType);

            if (fieldName.Equals("taskName"))
            {
                var allTasks = GetAllTasks(RecordsCache
                    .SelectMany(project => project.Tasks));
                var options = allTasks
                    .Where(task => task.AllowTimeEntry)
                    .Select(task => new OptionItemDto()
                    {
                        Text = task.Name,
                        Value = task.Id.ToString()
                    });
                return options;
            }

            return await RetrieveFilterOptionAsync(fieldName, reportType);
        }

        protected override async Task<IEnumerable<ProjectDto>> GetEntitiesAsync()
        {
            var projectResponse = await _apiProjectService.SearchEntitiesAsync(
                new ProjectsCriteria(), 
                new Paging(),
                ApiRequester.Admin);
            if (!projectResponse.IsSuccessful || projectResponse.Data.IsNullOrEmpty())
                return new List<ProjectDto>();
            return projectResponse.Data;
        }

        private IEnumerable<ProjectTaskDto> GetAllTasks(IEnumerable<ProjectTaskDto> tasks)
        {
            var allTasks = new List<ProjectTaskDto>();
            if (tasks.IsNullOrEmpty())
                return allTasks;

            foreach (var task in tasks)
            {
                var subTasks = GetAllTasks(task.Tasks);
                allTasks.AddRange(subTasks);

                task.Tasks = null;
                allTasks.Add(task);
            }
            return allTasks;
        }
    }
}
