using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.Domain
{
    public interface IProjectManagerService : IEntityServiceBase
    {
        Task<Response<List<ProjectManagerDto>>> GetProjectManagersAsync(
            Request<ProjectManagersCriteria> request);

        Task<Response<ProjectManagerDetailsDto>> GetProjectManagerAsync(Guid id);
    }
}
