using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Icmd.Domain
{
    public interface IAssetsService : IEntityServiceBase
    {
        Task<Response<List<DeviceDto>>> GetAssetsAsync(AssetCriteriaDto criteria);

        Task<Response<DeviceDto>> GetAssetAsync(Guid id);

        Task<Response<IdResponseDto>> CreateAssetAsync(AssetsCreateDto payload);

        Task<Response<IdResponseDto>> UpdateAssetAsync(
            Guid id,
            AssetsUpdateDto payload);
    }
}
