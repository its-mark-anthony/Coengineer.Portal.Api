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

            CreateMap<DeviceIoDto, DeviceIo>(MemberList.Destination);

            CreateMap<DeviceIoDto, DeviceIoCreateCommandModel>(MemberList.Destination);

            CreateMap<DeviceIoSaveDto, DeviceIoCreateCommandModel>(MemberList.Destination);

        }
    }
}
