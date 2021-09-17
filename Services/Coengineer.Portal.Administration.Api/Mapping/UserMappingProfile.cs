using System.Linq;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.Api
{
    public class UserMappingProfile : Profile
    {
        public UserMappingProfile()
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

            CreateMap<UserRole, UserRoleDto>(MemberList.Destination).ReverseMap();
            CreateMap<UserProject, UserProjectDto>(MemberList.Destination).ReverseMap();
        }
    }
}
