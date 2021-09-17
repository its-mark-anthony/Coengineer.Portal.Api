using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.Api
{
    public class ReportMappingProfile : Profile
    {
        public ReportMappingProfile()
        {
            CreateMap<Report, ReportDto>(MemberList.Destination).ReverseMap();
            CreateMap<Report, ReportDetailsDto>(MemberList.Destination).ReverseMap();
            CreateMap<Report, ReportCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<Report, ReportUpdateDto>(MemberList.Destination).ReverseMap();

            CreateMap<ReportFilterGroup, ReportFilterGroupDto>(MemberList.Destination).ReverseMap();
            CreateMap<ReportFilterGroup, ReportFilterGroupSaveDto>(MemberList.Destination).ReverseMap();
            CreateMap<ReportFilter, ReportFilterDto>(MemberList.Destination).ReverseMap();
            CreateMap<ReportFilter, ReportFilterSaveDto>(MemberList.Destination).ReverseMap();

            CreateMap<ReportColumn, ReportColumnDto>(MemberList.Destination).ReverseMap();
            CreateMap<ReportColumn, ReportColumnSaveDto>(MemberList.Destination).ReverseMap();

            CreateMap<ReportRowGroup, ReportRowGroupDto>(MemberList.Destination).ReverseMap();
            CreateMap<ReportRowGroup, ReportRowGroupSaveDto>(MemberList.Destination).ReverseMap();
        }
    }
}
