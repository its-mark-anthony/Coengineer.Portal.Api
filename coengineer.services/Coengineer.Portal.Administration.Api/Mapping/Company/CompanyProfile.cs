using AutoMapper;

using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.Api
{
    public class CompanyProfile : Profile
    {
        public CompanyProfile()
        {
            CreateMap<CompanySettingGeneralPatchDto, SettingCompanyRefDto>(MemberList.Destination).ForPatchableMembers();
            CreateMap<CompanySettingThemePatchDto, SettingCompanyRefDto>(MemberList.Destination).ForPatchableMembers();
        }
    }
}
