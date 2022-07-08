using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Electrical.Domain
{
    public interface ILookupService : IEntityServiceBase
    {

        Task<Response<List<DeviceDto>>> GetAssetsAsync();
    }
}
