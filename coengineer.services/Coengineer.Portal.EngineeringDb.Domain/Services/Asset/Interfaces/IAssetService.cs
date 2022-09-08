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

        Task<Response<IdResponseDto>> CreateTagAsync(TagSaveDto payload);

        Task<Response<IdResponseDto>> CreateDeviceTypeAsync(DeviceTypeSaveDto payload);
        Task<Response<IdResponseDto>> CreateDeviceTypeIoAsync(
            Guid id, DeviceTypeIoSaveDto payload);

        Task<Response<IdResponseDto>> CreateDeviceModelAsync(DeviceModelSaveDto payload);

        Task<Response<IdResponseDto>> CreateManufacturerAsync(ManufacturerSaveDto payload);

        Task<Response<IdResponseDto>> CreateJunctionBoxNumberAsync(JunctionBoxNumberSaveDto payload);

        Task<Response<IdResponseDto>> CreateReferenceDocumentAsync(ReferenceDocumentSaveDto payload);

        Task<Response<IdResponseDto>> CreateReferenceDocumentTypeAsync(ReferenceDocumentTypeSaveDto payload);

        Task<Response<IdResponseDto>> CreateServiceZoneAsync(ServiceZoneSaveDto payload);

        Task<Response<IdResponseDto>> CreateSkidNumberAsync(SkidNumberSaveDto payload);

        Task<Response<IdResponseDto>> CreateStandNumberAsync(StandNumberSaveDto payload);

        Task<Response<IdResponseDto>> CreateSubsystemCodeAsync(SubsystemCodeSaveDto payload);

        Task<Response<IdResponseDto>> CreateSystemCodeAsync(SystemCodeSaveDto payload);

    }
}
