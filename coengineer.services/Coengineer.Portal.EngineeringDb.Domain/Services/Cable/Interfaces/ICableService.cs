using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.EngineeringDb.Domain
{
    public interface ICableService : IEntityServiceBase
    {
        Task<Response<List<CableDto>>> GetCablesAsync(CableCriteriaDto criteria);
    }
}
