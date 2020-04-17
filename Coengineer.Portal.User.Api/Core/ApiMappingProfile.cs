using AutoMapper;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.User.Api
{
    public class ApiMappingProfile : Profile
    {
        public ApiMappingProfile()
        {
            CreateMap<DataLayer.User, UserDto>(MemberList.Destination).ReverseMap();

            CreateMap<DataLayer.User, UserCreateDto>(MemberList.Destination).ReverseMap();

            CreateMap<DataLayer.User, UserUpdateDto>(MemberList.Destination).ReverseMap();

            CreateMap<DataLayer.User, UserDetailsDto>(MemberList.Destination).ReverseMap();

            CreateMap<DataLayer.User, DataLayer.User>(MemberList.Destination).ReverseMap();
        }
    }
}
