using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.Api
{
    public class SettingsMappingProfile : Profile
    {
        public SettingsMappingProfile()
        {
            CreateMap<CoreSettingCategory, SettingCategoryDto>(MemberList.Destination)
                .ForMember(
                    destination => destination.Settings,
                    opt => opt.MapFrom(source => source.CoreSettings))
                .ReverseMap();

            CreateMap<CoreSetting, SettingDto>(MemberList.Destination)
                .ForMember(
                    destination => destination.Value,
                    opt => opt.MapFrom(source => source.DefaultValue))
                .ReverseMap();
        }
    }
}
