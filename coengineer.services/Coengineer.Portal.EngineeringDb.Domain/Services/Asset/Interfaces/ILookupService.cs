using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.EngineeringDb.Domain
{
    public interface ILookupService : IEntityServiceBase
    {

        Task<Response<List<DeviceDto>>> GetAssetsAsync();

        Task<Response<List<TagDto>>> GetTagsAsync();

        Task<Response<List<DeviceTypeDto>>> GetDeviceTypesAsync();

        Task<Response<List<ManufacturerDto>>> GetManufacturersAsync();

        Task<Response<List<DeviceModelDto>>> GetDeviceModelsAsync();

        Task<Response<List<SkidNumberDto>>> GetSkidNumbersAsync();

        Task<Response<List<StandNumberDto>>> GetStandNumbersAsync();

        Task<Response<List<JunctionBoxNumberDto>>> GetJunctionBoxNumbersAsync();

        Task<Response<List<ServiceZoneDto>>> GetServiceZonesAsync();

        Task<Response<List<SubsystemCodeDto>>> GetSubsystemCodesAsync(SubsystemCriteriaDto criteria);

        Task<Response<List<SystemCodeDto>>> GetSystemCodesAsync();

        Task<Response<List<ReferenceDocumentDto>>> GetReferenceDocumentsAsync(ReferenceDocumentCriteriaDto criteria);

        Task<Response<List<ReferenceDocumentTypeDto>>> GetReferenceDocumentTypesAsync();
    }
}
