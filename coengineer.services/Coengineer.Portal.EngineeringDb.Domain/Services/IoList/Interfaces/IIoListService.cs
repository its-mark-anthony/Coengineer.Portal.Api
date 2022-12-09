using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.EngineeringDb.Domain
{
    public interface IIoListService : IEntityServiceBase
    {
        Task<Response<List<IoListDto>>> GetIoListAsync(IoListCriteriaDto criteria);
    }
}
