using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.EngineeringDb.Domain
{
    public interface IAssetService : IEntityServiceBase
    {
        Task<Response<List<DeviceDto>>> GetAssetsAsync(AssetCriteriaDto criteria);

        Task<Response<DeviceDto>> GetAssetAsync(Guid id);

        Task<Response<IdResponseDto>> CreateAssetAsync(AssetCreateDto payload);

        Task<Response<IdResponseDto>> UpdateAssetAsync(
            Guid id,
            AssetUpdateDto payload);

        Task<Response<IdResponseDto>> PatchAssetAsync(Guid id, AssetPatchDto payload);

        Task<Response<IdResponseDto>> CreateAssetReferenceDocumentAsync(
            Guid id, DeviceReferenceDocumentSaveDto payload);

        Task<Response<IdResponseDto>> CreateAssetIoAsync(
            Guid id, DeviceIoSaveDto payload);

    }
}
