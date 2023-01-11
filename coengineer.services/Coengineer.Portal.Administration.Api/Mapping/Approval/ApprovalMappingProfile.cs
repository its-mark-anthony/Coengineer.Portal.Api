using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.Api
{
    public class ApprovalMappingProfile : Profile
    {
        public ApprovalMappingProfile()
        {
            CreateMap<ApprovalHistoriesCriteria, ApprovalHistoryListCriteria>(MemberList.Destination);
            CreateMap<ApprovalHistory, ApprovalHistoryDto>(MemberList.Destination).ReverseMap();
            CreateMap<ApprovalHistoryPatchDto, ApprovalHistory>(MemberList.Destination).ForPatchableMembers();

            CreateMap<Approver, ApproverDto>(MemberList.Destination).ReverseMap();
            CreateMap<Approver, ApproverCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<Approver, ApproverUpdateDto>(MemberList.Destination).ReverseMap();

            CreateMap<ApprovalPathsCriteriaDto, ApprovalPathListCriteria>(MemberList.Destination);
            CreateMap<ApprovalPathCreateDto, ApprovalPathCreateCommandModel>(MemberList.Destination);
            CreateMap<ApprovalPathUpdateDto, ApprovalPathUpdateCommandModel>(MemberList.Destination);
            CreateMap<ApprovalPathCloneDto, ApprovalPathCloneCommandModel>(MemberList.Destination);

            CreateMap<ApprovalPathItemsCriteriaDto, ApprovalPathItemListCriteria>(MemberList.Destination);
            CreateMap<ApprovalPathItemCreateDto, ApprovalPathItemCreateCommandModel>(MemberList.Destination);
            CreateMap<ApprovalPathItemUpdateDto, ApprovalPathItemUpdateCommandModel>(MemberList.Destination);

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
                    destination => destination.TargetEntityType,
                    opt => opt.MapFrom(source => source.EntityType))
                .ForMember(
                    destination => destination.Comment,
                    opt => opt.MapFrom(source => source.Comment))
                .ReverseMap();
        }
    }
}
