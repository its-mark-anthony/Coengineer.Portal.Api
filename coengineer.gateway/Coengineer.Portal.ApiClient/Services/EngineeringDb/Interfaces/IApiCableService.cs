using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiCableService : IApiClientBase
    {
        Task<Response<List<CableDto>>> GetCablesAsync(CableCriteriaDto criteria);
    }
}
