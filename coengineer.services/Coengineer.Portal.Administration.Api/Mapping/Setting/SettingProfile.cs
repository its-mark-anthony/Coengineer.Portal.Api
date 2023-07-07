using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.Api
{
    public class SettingProfile : Profile
    {
        public SettingProfile()
        {
            CreateMap<SettingUserPatchDto, SettingUser>(MemberList.Destination).ForPatchableMembers();
            CreateMap<SettingCompanyPatchDto, SettingCompany>(MemberList.Destination).ForPatchableMembers();
        }
    }
}
