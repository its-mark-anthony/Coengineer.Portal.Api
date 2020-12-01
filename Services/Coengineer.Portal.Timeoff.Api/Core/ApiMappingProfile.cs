using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Timeoff.DataLayer;

namespace Coengineer.Portal.Timeoff.Api
{
    public class ApiMappingProfile : Profile
    {
        public ApiMappingProfile()
        {
            CreateMap<DataLayer.Timeoff, TimeoffDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.Timeoff, TimeoffCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.Timeoff, TimeoffUpdateDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.Timeoff, TimeoffDetailsDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.Timeoff, TimeoffApprovalQueueDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.Timeoff, TimeoffReportDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.Timeoff, TimeoffReportResponseDto>(MemberList.Destination).ReverseMap();

            CreateMap<TimeoffApprovalHistory, TimeoffApprovalHistory>(MemberList.Destination).ReverseMap();
            CreateMap<TimeoffApprovalHistory, TimeoffApprovalHistoryDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimeoffApprovalHistory, TimeoffApprovalHistoryCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimeoffApprovalHistory, TimeoffApprovalHistoryUpdateDto>(MemberList.Destination).ReverseMap();
            CreateMap<TimeoffApprovalHistory, TimeoffApprovalHistoryDetailsDto>(MemberList.Destination).ReverseMap();
        }
    }
}
