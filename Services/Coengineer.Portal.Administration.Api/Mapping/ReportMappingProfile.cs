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
            CreateMap<ReportCreateDto, Report>(MemberList.Destination)
                .AfterMap((src, dest) =>
                {
                    dest.ReportRowGroups = null;
                })
                .ReverseMap();
            CreateMap<ReportUpdateDto, Report>(MemberList.Destination)
                .AfterMap((src, dest) =>
                {
                    dest.ReportRowGroups = null;
                })
                .ReverseMap();

            CreateMap<ReportFilter, ReportFilterDto>(MemberList.Destination).ReverseMap();
            CreateMap<ReportFilter, ReportFilterSaveDto>(MemberList.Destination).ReverseMap();

            CreateMap<ReportColumn, ReportColumnDto>(MemberList.Destination).ReverseMap();
            CreateMap<ReportColumn, ReportColumnSaveDto>(MemberList.Destination).ReverseMap();

            CreateMap<ReportRowGroup, ReportRowGroupDto>(MemberList.Destination).ReverseMap();
            CreateMap<ReportRowGroup, ReportRowGroupSaveDto>(MemberList.Destination).ReverseMap();
        }
    }
}
