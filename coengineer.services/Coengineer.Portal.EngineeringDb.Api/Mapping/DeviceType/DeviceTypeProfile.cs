using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.EngineeringDb.DataLayer;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.EngineeringDb.Api
{
    public class DeviceTypeProfile : Profile
    {
        public DeviceTypeProfile()
        {
            CreateMap<DeviceTypeCriteriaDto, DeviceTypeCriteria>(MemberList.Destination);

            CreateMap<DeviceTypeIoCriteriaDto, DeviceTypeIoCriteria>(MemberList.Destination);

            CreateMap<DeviceTypeIoPatchDto, DeviceTypeIo>(MemberList.Destination).ForPatchableMembers();
        }
    }
}
