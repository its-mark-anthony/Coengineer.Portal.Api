using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Electrical.DataLayer;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Electrical.Api
{
    public class ApiMappingProfile : Profile
    {
        public ApiMappingProfile()
        {
            CreateMap<Device, DeviceDto>(MemberList.Destination);

            CreateMap<AssetCriteriaDto, AssetCriteria>(MemberList.Destination);

            CreateMap<AssetCreateDto, AssetCreateCommandModel>(MemberList.Destination);

            CreateMap<AssetUpdateDto, AssetUpdateCommandModel>(MemberList.Destination);

            CreateMap<DeviceReferenceDocumentDto, DeviceReferenceDocumentCreateCommandModel>(MemberList.Destination);

            CreateMap<AssetPatchDto, Device>(MemberList.Destination).ForPatchableMembers();
        }
    }
}
