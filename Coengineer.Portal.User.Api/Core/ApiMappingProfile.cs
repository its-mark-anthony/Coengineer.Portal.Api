using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.User.DataLayer;

namespace Coengineer.Portal.User.Api
{
    public class ApiMappingProfile : Profile
    {
        public ApiMappingProfile()
        {
            CreateMap<DataLayer.User, DataLayer.User>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.User, UserDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.User, UserDetailsDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.User, UserCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.User, UserUpdateDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.User, UserIdentityDto>(MemberList.Destination)
               .ForMember(
                    destination => destination.UserId,
                    opt => opt.MapFrom(source => source.Id))
               .ReverseMap();
            CreateMap<DataLayer.User, IUserContext>(MemberList.Destination).ReverseMap();

            CreateMap<Approver, Approver>(MemberList.Destination).ReverseMap();
            CreateMap<Approver, ApproverDto>(MemberList.Destination).ReverseMap();
            CreateMap<Approver, ApproverDetailsDto>(MemberList.Destination).ReverseMap();
            CreateMap<Approver, ApproverCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<Approver, ApproverUpdateDto>(MemberList.Destination).ReverseMap();

            CreateMap<ApprovalPath, ApprovalPath>(MemberList.Destination).ReverseMap();
            CreateMap<ApprovalPath, ApprovalPathDto>(MemberList.Destination).ReverseMap();
            CreateMap<ApprovalPath, ApprovalPathDetailsDto>(MemberList.Destination).ReverseMap();
            CreateMap<ApprovalPath, ApprovalPathCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<ApprovalPath, ApprovalPathUpdateDto>(MemberList.Destination).ReverseMap();
        }
    }
}
