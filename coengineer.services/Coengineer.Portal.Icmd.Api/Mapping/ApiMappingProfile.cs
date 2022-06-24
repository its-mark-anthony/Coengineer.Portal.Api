using AutoMapper;
using Coengineer.Portal.Icmd.DataLayer;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Icmd.Api
{
    public class ApiMappingProfile : Profile
    {
        public ApiMappingProfile()
        {
            CreateMap<Device, DeviceDto>(MemberList.Destination);
            CreateMap<AssetCriteriaDto, AssetCriteria>(MemberList.Destination);

            CreateMap<AssetsCreateDto, AssetCreateCommandModel>(MemberList.Destination);

            CreateMap<AssetsUpdateDto, AssetUpdateCommandModel>(MemberList.Destination);
        }
    }
}
