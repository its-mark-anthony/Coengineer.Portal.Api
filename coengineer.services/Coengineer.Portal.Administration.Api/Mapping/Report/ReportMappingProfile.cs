using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.Api
{
    public class ReportMappingProfile : Profile
    {
        public ReportMappingProfile()
        {
            CreateMap<ReportsCriteriaDto, ReportCriteria>(MemberList.Destination);
            CreateMap<ReportCreateDto, ReportCreateCommandModel>(MemberList.Destination);
            CreateMap<ReportCreateDto, ReportRowGroupCreateCommandModel>(MemberList.Destination);
            CreateMap<ReportUpdateDto, ReportUpdateCommandModel>(MemberList.Destination);
            CreateMap<ReportUpdateDto, ReportRowGroupCreateCommandModel>(MemberList.Destination);
        }
    }
}
