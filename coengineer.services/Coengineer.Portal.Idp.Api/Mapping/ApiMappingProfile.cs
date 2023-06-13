using AutoMapper;
using Coengineer.Portal.Idp.DataLayer;
using Coengineer.Portal.Idp.Models;
using Microsoft.AspNetCore.Identity;

namespace Coengineer.Portal.Idp.Api
{
    public class ApiMappingProfile : Profile
    {
        public ApiMappingProfile()
        {
            #region Misc
            CreateMap<ErrorDto, IdentityError>(MemberList.Destination).ReverseMap();
            CreateMap<RoleDto, ApplicationRole>(MemberList.Destination).ReverseMap();
            CreateMap<IdentityResultDto, IdentityResult>(MemberList.Destination).ReverseMap();
            #endregion

            #region Users
            CreateMap<UserRequestDto, ApplicationUser>(MemberList.Destination).ReverseMap();
            CreateMap<UserDto, ApplicationUser>(MemberList.Destination).ReverseMap();
                //.ForMember(
                //    destination => destination.Errors,
                //    opt => opt.MapFrom(source => source.Errors)).ReverseMap();
            #endregion

            #region Login
            CreateMap<LoginRequestDto, ApplicationUser>(MemberList.Destination).ReverseMap();
            CreateMap<LoginDto, SignInResult>(MemberList.Destination).ReverseMap();
            #endregion
        }
    }
}
