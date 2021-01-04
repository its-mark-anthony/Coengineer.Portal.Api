using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.DataLayer;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IProjectManagerService
        : IEntityServiceBase<AdministrationDbContext,
            ProjectManager,
            ProjectManagerDto,
            ProjectManagerDetailsDto,
            ProjectManagerCreateDto,
            ProjectManagerUpdateDto,
            ProjectManagersCriteria>
    {

    }
}
