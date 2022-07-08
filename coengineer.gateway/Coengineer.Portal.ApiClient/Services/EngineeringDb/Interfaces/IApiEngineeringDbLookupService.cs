using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiEngineeringDbLookupService : IApiClientBase
    {
        Task<Response<List<DeviceDto>>> GetAssetsAsync();
    }
}
