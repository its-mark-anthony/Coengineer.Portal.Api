using System.Threading.Tasks;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IJobService
        : IEntityServiceBase<AdministrationDbContext,
            Job,
            JobDto,
            JobDto,
            JobSaveDto,
            JobSaveDto,
            JobsCriteria>
    {
        Task<ServiceEntityResponse<JobConnectionDto>> GetConnectionAsync();
    }
}
