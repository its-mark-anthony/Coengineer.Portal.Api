using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.EngineeringDb.DataLayer;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.EngineeringDb.Api
{
    public class ApiMappingProfile : Profile
    {
        public ApiMappingProfile()
        {
            CreateMap<Device, DeviceDto>(MemberList.Destination);

            CreateMap<AssetCriteriaDto, AssetCriteria>(MemberList.Destination);

            CreateMap<AssetCreateDto, AssetCreateCommandModel>(MemberList.Destination);

            CreateMap<AssetUpdateDto, AssetUpdateCommandModel>(MemberList.Destination);

            CreateMap<DeviceReferenceDocumentDto, DeviceReferenceDocument>(MemberList.Destination);

            CreateMap<DeviceReferenceDocumentDto, DeviceReferenceDocumentCreateCommandModel>(MemberList.Destination);

            CreateMap<DeviceReferenceDocumentSaveDto, DeviceReferenceDocumentCreateCommandModel>(MemberList.Destination);

            CreateMap<SubsystemCriteriaDto, SubsystemCodeCriteria>(MemberList.Destination);

            CreateMap<ReferenceDocumentCriteriaDto, ReferenceDocumentCriteria>(MemberList.Destination);

            CreateMap<DeviceTypeDto, DeviceType>(MemberList.Destination);

            CreateMap<DeviceModelDto, DeviceModel>(MemberList.Destination);

            CreateMap<ManufacturerDto, Manufacturer>(MemberList.Destination);

            CreateMap<SkidNumberDto, SkidNumber>(MemberList.Destination);

            CreateMap<StandNumberDto, StandNumber>(MemberList.Destination);

            CreateMap<JunctionBoxNumberDto, JunctionBoxNumber>(MemberList.Destination);

            CreateMap<NatureOfSignalDto, NatureOfSignal>(MemberList.Destination);

            CreateMap<FailStateDto, FailState>(MemberList.Destination);

            CreateMap<ServiceZoneDto, ServiceZone>(MemberList.Destination);

            CreateMap<ServiceBankDto, ServiceBank>(MemberList.Destination);

            CreateMap<ServiceTrainDto, ServiceTrain>(MemberList.Destination);

            CreateMap<SystemCodeDto, SystemCode>(MemberList.Destination);

            CreateMap<SubsystemCodeDto, SubsystemCode>(MemberList.Destination);

            CreateMap<AssetPatchDto, Device>(MemberList.Destination).ForPatchableMembers();

            CreateMap<DeviceTypeIoDto, DeviceTypeIo>(MemberList.Destination);

            CreateMap<DeviceTypeIoDto, DeviceTypeIoCreateCommandModel>(MemberList.Destination);

            CreateMap<DeviceTypeIoSaveDto, DeviceTypeIoCreateCommandModel>(MemberList.Destination);

            CreateMap<TagSaveDto, TagCreateCommandModel>(MemberList.Destination);

            CreateMap<DeviceModelSaveDto, DeviceModelCreateCommandModel>(MemberList.Destination);

            CreateMap<DeviceTypeSaveDto, DeviceTypeCreateCommandModel>(MemberList.Destination);

            CreateMap<JunctionBoxNumberSaveDto, JunctionBoxNumberCreateCommandModel>(MemberList.Destination);

            CreateMap<ManufacturerSaveDto, ManufacturerCreateCommandModel>(MemberList.Destination);

            CreateMap<ReferenceDocumentSaveDto, ReferenceDocumentCreateCommandModel>(MemberList.Destination);

            CreateMap<ReferenceDocumentTypeSaveDto, ReferenceDocumentTypeCreateCommandModel>(MemberList.Destination);

            CreateMap<ServiceZoneSaveDto, ServiceZoneCreateCommandModel>(MemberList.Destination);

            CreateMap<SkidNumberSaveDto, SkidNumberCreateCommandModel>(MemberList.Destination);

            CreateMap<StandNumberSaveDto, StandNumberCreateCommandModel>(MemberList.Destination);

            CreateMap<SubsystemCodeSaveDto, SubsystemCreateCommandModel>(MemberList.Destination);

            CreateMap<SystemCodeSaveDto, SystemCreateCommandModel>(MemberList.Destination);
        }
    }
}
