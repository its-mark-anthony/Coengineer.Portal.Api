using System;
using System.Collections.Generic;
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

            return await RetrieveFilterOptionAsync(fieldName, reportType);
        }

        protected override async Task<IEnumerable<ProjectDto>> GetEntitiesAsync()
        {
            var projectResponse = await _apiProjectService.GetEntitiesAsync(
                new DbRequest<ProjectsCriteria>(), 
                ApiRequester.Admin);
            if (!projectResponse.IsSuccessful || projectResponse.Data.IsNullOrEmpty())
                return new List<ProjectDto>();
            return projectResponse.Data;
        }
    }
}
