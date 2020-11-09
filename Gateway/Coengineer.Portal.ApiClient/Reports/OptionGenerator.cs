using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public class OptionGenerator
    {
        private readonly IApiUserService _apiUsersService;
        private readonly IApiProjectService _apiProjectService;
        private readonly IApiTimesheetService _apiTimesheetService;
        private readonly IApiTimeoffService _apiTimeoffService;

        private readonly Dictionary<EntityType, IOptionsBase> _optionRetrievers;

        // TODO: Find a way to remove the parameters
        public OptionGenerator(
            IApiUserService apiUserService,
            IApiProjectService apiProjectService,
            IApiTimeoffService apiTimeoffService,
            IApiTimesheetService apiTimesheetService)
        {
            _apiUsersService = apiUserService;
            _apiTimesheetService = apiTimesheetService;
            _apiTimeoffService = apiTimeoffService;
            _apiProjectService = apiProjectService;

            _optionRetrievers = new Dictionary<EntityType, IOptionsBase>()
            {
                { EntityType.User, new UserOptions(_apiUsersService) },
                { EntityType.Project, new ProjectOptions(_apiProjectService) },
                { EntityType.Timeoff, new TimeoffOptions(_apiTimeoffService) },
                { EntityType.Timesheet, new TimesheetOptions(_apiTimesheetService) }
            };
        }

        public async Task<IEnumerable<OptionItemDto>> GetOptionsAsync(EntityType entityType, string fieldName)
        {
            var isObtained = _optionRetrievers.TryGetValue(entityType, out var optionRetriever);
            if (!isObtained) throw new KeyNotFoundException();

            return await optionRetriever.GetFilterOptionAsync(fieldName);
        }

    }
}
