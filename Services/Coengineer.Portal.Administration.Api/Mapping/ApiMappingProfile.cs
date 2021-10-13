using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.Api
{
    public class ApiMappingProfile : Profile
    {
        public ApiMappingProfile()
        {
            CreateMap<Position, PositionDto>(MemberList.Destination).ReverseMap();
            CreateMap<Position, PositionCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<Position, PositionUpdateDto>(MemberList.Destination).ReverseMap();

            CreateMap<Role, RoleDto>(MemberList.Destination).ReverseMap();
            CreateMap<Role, RoleCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<Role, RoleUpdateDto>(MemberList.Destination).ReverseMap();
            CreateMap<Permission, PermissionDto>(MemberList.Destination).ReverseMap();
            CreateMap<RolePermission, RolePermissionDto>(MemberList.Destination).ReverseMap();

            // TODO (elliot): Find alternative solution to avoid ignoring properties
            CreateMap<ApprovalPathItem, ApprovalPathItemDto>(MemberList.Destination)
                .ReverseMap()
                .ForPath(source => source.Approver,
                    option => option.Ignore());
            CreateMap<ApprovalPathItem, ApprovalPathItemCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<ApprovalPathItem, ApprovalPathItemUpdateDto>(MemberList.Destination).ReverseMap();

            CreateMap<UserModuleApprovalPath, UserModuleApprovalPathDto>(MemberList.Destination).ReverseMap();

            CreateMap<Module, ModuleDto>(MemberList.Destination).ReverseMap();

            CreateMap<Company, CompanyDto>(MemberList.Destination).ReverseMap();
            CreateMap<Company, CompanyDetailsDto>(MemberList.Destination).ReverseMap();
            CreateMap<Company, CompanyCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<Company, CompanyUpdateDto>(MemberList.Destination).ReverseMap();

            CreateMap<Department, DepartmentDto>(MemberList.Destination).ReverseMap();
            CreateMap<Department, DepartmentCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<Department, DepartmentUpdateDto>(MemberList.Destination).ReverseMap();

            CreateMap<ProjectManager, ProjectManagerDto>(MemberList.Destination)
                .ForMember(
                    destination => destination.UserFullName,
                    opt => opt.MapFrom(source => $"{ source.User.FirstName } { source.User.LastName }"))
                .ReverseMap();
            CreateMap<ProjectManager, ProjectManagerDetailsDto>(MemberList.Destination)
                .ForMember(
                    destination => destination.UserFullName,
                    opt => opt.MapFrom(source => $"{ source.User.FirstName } { source.User.LastName }"))
                .ReverseMap();
            CreateMap<ProjectManager, ProjectManagerCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<ProjectManager, ProjectManagerUpdateDto>(MemberList.Destination).ReverseMap();
        }
    }
}
