using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiAssetService : IApiClientBase
    {

        Task<Response<List<DeviceDto>>> GetAssetsAsync(AssetCriteriaDto criteria);

        Task<Response<DeviceDto>> GetAssetAsync(Guid id);
    }
}
