using System.Linq;
using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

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

            CreateMap<User, IUserContext>(MemberList.Destination)
               .ForMember(
                    destination => destination.UserId,
                    opt => opt.MapFrom(source => source.Id))
               .ForMember(
                    destination => destination.CompanyId,
                    opt => opt.MapFrom(source => source.CompanyId))
                .ReverseMap();
            CreateMap<IUserContext, UserIdentityDto>(MemberList.Destination).ReverseMap();

            CreateMap<User, UserIdentityDto>(MemberList.Destination)
               .ForMember(
                    destination => destination.UserId,
                    opt => opt.MapFrom(source => source.Id))
               .ForMember(
                    destination => destination.CompanyId,
                    opt => opt.MapFrom(source => source.CompanyId))
               .ReverseMap();

            CreateMap<UserRole, UserRoleDto>(MemberList.Destination).ReverseMap();
            CreateMap<UserProject, UserProjectDto>(MemberList.Destination).ReverseMap();
        }
    }
}
