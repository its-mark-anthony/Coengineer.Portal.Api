using AutoMapper;
using Coengineer.Portal.Idp.DataLayer;
using Coengineer.Portal.Idp.DataLayer.Queries;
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
            CreateMap<AuthRoleDto, AuthRole>(MemberList.Destination).ReverseMap();
            CreateMap<AuthIdentityResultDto, IdentityResult>(MemberList.Destination).ReverseMap();
            #endregion

            #region Users
            CreateMap<AuthUserRequestDto, AuthUser>(MemberList.Destination)
                .ForMember(
                    destination => destination.UserName,
                    opt => opt.MapFrom(source => source.UserName.ToLower()))
                .ForMember(
                    destination => destination.Email,
                    opt => opt.MapFrom(source => source.Email.ToLower()))
                .ReverseMap();
            CreateMap<AuthUserDto, AuthUser>(MemberList.Destination).ReverseMap();
                //.ForMember(
                //    destination => destination.Errors,
                //    opt => opt.MapFrom(source => source.Errors)).ReverseMap();
            #endregion

            #region Login
            CreateMap<LoginRequestDto, AuthUser>(MemberList.Destination).ReverseMap();
            CreateMap<LoginDto, SignInResult>(MemberList.Destination).ReverseMap();
            #endregion

            #region Company
            CreateMap<AuthCompanyFilterDto, CompanyQueryFilter>(MemberList.Destination);
            #endregion
        }
    }
}
