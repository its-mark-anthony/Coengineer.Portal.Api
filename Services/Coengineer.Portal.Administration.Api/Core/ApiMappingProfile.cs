using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.DataLayer;

namespace Coengineer.Portal.Administration.Api
{
    public class ApiMappingProfile : Profile
    {
        public ApiMappingProfile()
        {
            CreateMap<User, User>(MemberList.Destination).ReverseMap();
            CreateMap<User, UserDto>(MemberList.Destination).ReverseMap();
            CreateMap<User, UserDetailsDto>(MemberList.Destination).ReverseMap();
            CreateMap<User, UserCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<User, UserUpdateDto>(MemberList.Destination).ReverseMap();
            CreateMap<User, UserIdentityDto>(MemberList.Destination)
               .ForMember(
                    destination => destination.UserId,
                    opt => opt.MapFrom(source => source.Id))
               .ReverseMap();
            CreateMap<User, IUserContext>(MemberList.Destination).ReverseMap();

            CreateMap<Approver, Approver>(MemberList.Destination).ReverseMap();
            CreateMap<Approver, ApproverDto>(MemberList.Destination).ReverseMap();
            CreateMap<Approver, ApproverCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<Approver, ApproverUpdateDto>(MemberList.Destination).ReverseMap();

            CreateMap<ApprovalPath, ApprovalPath>(MemberList.Destination).ReverseMap();
            CreateMap<ApprovalPath, ApprovalPathDto>(MemberList.Destination).ReverseMap();

            CreateMap<ApprovalPathItem, ApprovalPathItem>(MemberList.Destination).ReverseMap();
            CreateMap<ApprovalPathItem, ApprovalPathItemDto>(MemberList.Destination).ReverseMap();

            CreateMap<UserModuleApprovalPath, UserModuleApprovalPath>(MemberList.Destination).ReverseMap();
            CreateMap<UserModuleApprovalPath, UserModuleApprovalPathDto>(MemberList.Destination).ReverseMap();

            CreateMap<Module, Module>(MemberList.Destination).ReverseMap();
            CreateMap<Module, ModuleDto>(MemberList.Destination).ReverseMap();

            CreateMap<Company, Company>(MemberList.Destination).ReverseMap();
            CreateMap<Company, CompanyDto>(MemberList.Destination).ReverseMap();

            CreateMap<Department, Department>(MemberList.Destination).ReverseMap();
            CreateMap<Department, DepartmentDto>(MemberList.Destination).ReverseMap();
        }
    }
}
