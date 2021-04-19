using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.DataLayer;
using System.Linq;

namespace Coengineer.Portal.Administration.Api
{
    public class ApiMappingProfile : Profile
    {
        public ApiMappingProfile()
        {
            CreateMap<User, UserDto>(MemberList.Destination)
                .ForMember(
                    destination => destination.CompanyName,
                    opt => opt.MapFrom(source => source.Company.Name))
                .ForMember(
                    destination => destination.PositionName,
                    opt => opt.MapFrom(source => source.Position.Name))
                .ReverseMap();
            CreateMap<User, UserDetailsDto>(MemberList.Destination)
                .ForMember(
                    destination => destination.Roles,
                    opt => opt.MapFrom(source => source.UserRoles.Select(item => item.Role)))
                .ForMember(
                    destination => destination.PositionName,
                    opt => opt.MapFrom(source => source.Position.Name))
                .ForMember(
                    destination => destination.SettingCategories,
                    opt => opt.MapFrom(source => source.UserSettingCategories.Select(item => item.SettingCategory)))
                .ReverseMap();
            CreateMap<User, UserCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<User, UserUpdateDto>(MemberList.Destination).ReverseMap();
            CreateMap<User, UserIdentityDto>(MemberList.Destination)
               .ForMember(
                    destination => destination.UserId,
                    opt => opt.MapFrom(source => source.Id))
               .ForMember(
                    destination => destination.Permissions,
                    opt => opt.MapFrom(source =>
                        source.UserRoles
                        .SelectMany(item => item.Role.RolePermissions
                            .Select(rolePermission => rolePermission.Permission.Code))
                        .Distinct()
                        .OrderBy(item => item)))
               .ReverseMap();
            CreateMap<User, IUserContext>(MemberList.Destination).ReverseMap();

            CreateMap<Position, PositionDto>(MemberList.Destination).ReverseMap();
            CreateMap<Position, PositionCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<Position, PositionUpdateDto>(MemberList.Destination).ReverseMap();

            CreateMap<UserRole, UserRoleDto>(MemberList.Destination).ReverseMap();
            CreateMap<UserProject, UserProjectDto>(MemberList.Destination).ReverseMap();

            CreateMap<Role, RoleDto>(MemberList.Destination).ReverseMap();
            CreateMap<Role, RoleCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<Role, RoleUpdateDto>(MemberList.Destination).ReverseMap();
            CreateMap<Permission, PermissionDto>(MemberList.Destination).ReverseMap();
            CreateMap<RolePermission, RolePermissionDto>(MemberList.Destination).ReverseMap();

            CreateMap<Approver, ApproverDto>(MemberList.Destination).ReverseMap();
            CreateMap<Approver, ApproverCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<Approver, ApproverUpdateDto>(MemberList.Destination).ReverseMap();

            CreateMap<ApprovalPath, ApprovalPathDto>(MemberList.Destination).ReverseMap();
            CreateMap<ApprovalPath, ApprovalPathCloneDto>(MemberList.Destination).ReverseMap();
            CreateMap<ApprovalPath, ApprovalPathCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<ApprovalPath, ApprovalPathUpdateDto>(MemberList.Destination).ReverseMap();
            CreateMap<ApprovalPath, ApprovalPathDetailsDto>(MemberList.Destination).ReverseMap();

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
            CreateMap<Company, CompanyDetailsDto>(MemberList.Destination)
                 .ForMember(
                    destination => destination.SettingCategories,
                    opt => opt.MapFrom(source => source.CompanySettingCategories.Select(item => item.SettingCategory)))
                .ReverseMap();
            CreateMap<Company, CompanyCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<Company, CompanyUpdateDto>(MemberList.Destination).ReverseMap();

            CreateMap<Department, DepartmentDto>(MemberList.Destination).ReverseMap();
            CreateMap<Department, DepartmentCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<Department, DepartmentUpdateDto>(MemberList.Destination).ReverseMap();

            CreateMap<Report, ReportCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<Report, ReportUpdateDto>(MemberList.Destination).ReverseMap();
            CreateMap<Report, ReportDetailsDto>(MemberList.Destination)
                 .ForMember(
                    destination => destination.UserFullName,
                    opt => opt.MapFrom(source => $"{ source.User.FirstName } { source.User.LastName }"))
                .ForMember(
                    destination => destination.ModuleName,
                    opt => opt.MapFrom(source => source.Module.Name))
                .ReverseMap();
            CreateMap<Report, ReportDto>(MemberList.Destination)
                .ForMember(
                    destination => destination.UserFullName,
                    opt => opt.MapFrom(source => $"{ source.User.FirstName } { source.User.LastName }"))
                .ForMember(
                    destination => destination.ModuleName,
                    opt => opt.MapFrom(source => source.Module.Name))
                .ReverseMap();

            CreateMap<ReportFilterColumnGroup, ReportFilterColumnGroupDto>(MemberList.Destination).ReverseMap();
            CreateMap<ReportFilterColumnGroup, ReportFilterColumnGroupSaveDto>(MemberList.Destination).ReverseMap();

            CreateMap<ModuleTemplateColumnGroup, ModuleTemplateColumnGroupDto>(MemberList.Destination).ReverseMap();
            CreateMap<ModuleTemplateColumnGroup, ModuleTemplateColumnGroupSaveDto>(MemberList.Destination).ReverseMap();
            CreateMap<ModuleTemplateFilterGroup, ModuleTemplateFilterGroupDto>(MemberList.Destination).ReverseMap();

            CreateMap<ReportColumn, ReportColumnDto>(MemberList.Destination).ReverseMap();
            CreateMap<ReportColumn, ReportColumnSaveDto>(MemberList.Destination).ReverseMap();

            CreateMap<ReportFilter, ReportFilterDto>(MemberList.Destination).ReverseMap();
            CreateMap<ReportFilter, ReportFilterSaveDto>(MemberList.Destination).ReverseMap();

            CreateMap<ModuleTemplate, ModuleTemplateDto>(MemberList.Destination).ReverseMap();
            CreateMap<ModuleTemplateColumn, ModuleTemplateColumnDto>(MemberList.Destination).ReverseMap();
            CreateMap<ModuleTemplateColumn, ModuleTemplateColumnSaveDto>(MemberList.Destination).ReverseMap();
            CreateMap<ModuleTemplateFilter, ModuleTemplateFilterDto>(MemberList.Destination).ReverseMap();

            CreateMap<Column, ColumnDto>(MemberList.Destination).ReverseMap();

            CreateMap<ReportRowGroup, ReportRowGroupDto>(MemberList.Destination)
                .ForMember(
                    destination => destination.ColumnName,
                    opt => opt.MapFrom(source => source.ReportColumn.Column.Name))
                .ReverseMap();
            CreateMap<ReportRowGroup, ReportRowGroupSaveDto>(MemberList.Destination).ReverseMap();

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

            CreateMap<SettingCategory, SettingCategoryDto>(MemberList.Destination).ReverseMap();
            CreateMap<SettingCategory, SettingCategoryUpdateDto>(MemberList.Destination).ReverseMap();
            CreateMap<Setting, SettingDto>(MemberList.Destination).ReverseMap();
            CreateMap<Setting, SettingUpdateDto>(MemberList.Destination).ReverseMap();

            CreateMap<ApprovalHistory, ApprovalHistoryDto>(MemberList.Destination).ReverseMap();
            CreateMap<ApprovalHistory, ApprovalHistoryCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<ApprovalHistory, ApprovalHistoryUpdateDto>(MemberList.Destination).ReverseMap();

            CreateMap<Job, JobDto>(MemberList.Destination)
                .ForMember(
                    destination => destination.CompanyName,
                    opt => opt.MapFrom(source => source.Company.Name))
                .ReverseMap();
            CreateMap<Job, JobSaveDto>(MemberList.Destination).ReverseMap();

            CreateMap<EntityStatus, EntityStatusDto>(MemberList.Destination).ReverseMap();
        }
    }
}
