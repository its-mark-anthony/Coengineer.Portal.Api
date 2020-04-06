using AutoMapper;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Approver.Api
{
    public class ApiMappingProfile : Profile
    {
        public ApiMappingProfile()
        {
            CreateMap<DataLayer.Approver, ApproverDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.ApprovalPath, ApprovalPathDto>(MemberList.Destination).ReverseMap();

            CreateMap<DataLayer.Approver, ApproverCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.ApprovalPath, ApprovalPathCreateDto>(MemberList.Destination).ReverseMap();

            CreateMap<DataLayer.Approver, ApproverUpdateDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.ApprovalPath, ApprovalPathUpdateDto>(MemberList.Destination).ReverseMap();

            CreateMap<DataLayer.Approver, ApproverDetailsDto>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.ApprovalPath, ApprovalPathDetailsDto>(MemberList.Destination).ReverseMap();

            CreateMap<DataLayer.Approver, DataLayer.Approver>(MemberList.Destination).ReverseMap();
            CreateMap<DataLayer.ApprovalPath, DataLayer.ApprovalPath>(MemberList.Destination).ReverseMap();
        }
    }
}
