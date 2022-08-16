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

            CreateMap<AssetPatchDto, Device>(MemberList.Destination).ForPatchableMembers();
        }
    }
}
