using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.Api
{
    public class ApprovalMappingProfile : Profile
    {
        public ApprovalMappingProfile()
        {
            CreateMap<ApprovalHistory, ApprovalHistoryDto>(MemberList.Destination).ReverseMap();

            CreateMap<Approver, ApproverDto>(MemberList.Destination).ReverseMap();
            CreateMap<Approver, ApproverCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<Approver, ApproverUpdateDto>(MemberList.Destination).ReverseMap();

            CreateMap<ApprovalPath, ApprovalPathDto>(MemberList.Destination).ReverseMap();
            CreateMap<ApprovalPath, ApprovalPathCloneDto>(MemberList.Destination).ReverseMap();
            CreateMap<ApprovalPath, ApprovalPathCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<ApprovalPath, ApprovalPathUpdateDto>(MemberList.Destination).ReverseMap();
            CreateMap<ApprovalPath, ApprovalPathDetailsDto>(MemberList.Destination).ReverseMap();

            CreateMap<ApprovalPathsCriteria, ApprovalPathListCriteria>(MemberList.Destination);

            CreateMap<ApprovalProcessor, ApprovalProcessorDto>(MemberList.Destination).ReverseMap();
            CreateMap<ApprovalStatusItem, ApprovalStatusDto>(MemberList.Destination).ReverseMap();
            CreateMap<ApprovalQueueItem, ApprovalQueueDto>(MemberList.Destination).ReverseMap();
            CreateMap<ApprovalStatistics, ApprovalStatisticsDto>(MemberList.Destination).ReverseMap();

            CreateMap<ApprovalActionRequestDto, ApprovalHistory>(MemberList.Destination)
                .ForMember(
                    destination => destination.ActionStatus,
                    opt => opt.MapFrom(source => source.Action))
                .ForMember(
                    destination => destination.EntityId,
                    opt => opt.MapFrom(source => source.EntityId))
                .ForMember(
                    destination => destination.ModuleCode,
                    opt => opt.MapFrom(source => source.EntityType))
                .ForMember(
                    destination => destination.Comment,
                    opt => opt.MapFrom(source => source.Comment))
                .ReverseMap();

            CreateMap<EntityModuleApprovalPath, EntityModuleApprovalPathDto>(MemberList.Destination)
                .ReverseMap();
            CreateMap<EntityModuleApprovalPath, EntityModuleApprovalPathCreateDto>(MemberList.Destination)
                .ReverseMap();
        }
    }
}
