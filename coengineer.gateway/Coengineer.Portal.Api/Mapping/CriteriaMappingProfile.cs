using System;
using System.Collections.Generic;
using AutoMapper;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Api
{
    public class CriteriaMappingProfile : Profile
    {
        public CriteriaMappingProfile()
        {
            CreateMap<ApprovalHistoriesCriteriaDto, ApprovalHistoriesCriteria>(MemberList.Destination)
                .ForMember(
                    destination => destination.EntityIds,
                    opt => opt.MapFrom(source => source.EntityId.HasValue ? new List<Guid>() { source.EntityId.Value } : null))
                .ReverseMap();
            CreateMap<ApprovalPathsCriteriaDto, ApprovalPathsCriteria>(MemberList.Destination).ReverseMap();
            CreateMap<ApprovalQueueCriteriaDto, ApprovalQueueCriteria>(MemberList.Destination).ReverseMap();
            CreateMap<ApprovalPathItemsCriteriaDto, ApprovalPathItemsCriteria>(MemberList.Destination).ReverseMap();
            CreateMap<UserModuleApprovalPathsCriteriaDto, UserModuleApprovalPathsCriteria>(MemberList.Destination).ReverseMap();

            CreateMap<ApproversCriteriaDto, ApproversCriteria>(MemberList.Destination).ReverseMap();

            CreateMap<AttachmentsCriteriaDto, AttachmentsCriteria>(MemberList.Destination).ReverseMap();

            CreateMap<ProjectsCriteriaDto, ProjectsCriteria>(MemberList.Destination).ReverseMap();
            CreateMap<ProjectTasksCriteriaDto, ProjectTasksCriteria>(MemberList.Destination).ReverseMap();
            CreateMap<ProjectBudgetCriteriaDto, ProjectBudgetCriteria>(MemberList.Destination).ReverseMap();

            CreateMap<ReportColumnGroupsCriteriaDto, ReportColumnGroupsCriteria>(MemberList.Destination).ReverseMap();
            CreateMap<ReportColumnsCriteriaDto, ReportColumnsCriteria>(MemberList.Destination).ReverseMap();
            CreateMap<ReportFilterColumnGroupCriteriaDto, ReportFilterColumnGroupCriteria>(MemberList.Destination).ReverseMap();
            CreateMap<ReportFiltersCriteriaDto, ReportFiltersCriteria>(MemberList.Destination).ReverseMap();
            CreateMap<ReportsCriteriaDto, ReportsCriteria>(MemberList.Destination).ReverseMap();

            CreateMap<UserProjectsCriteriaDto, UserProjectsCriteria>(MemberList.Destination).ReverseMap();
            CreateMap<UserRolesCriteriaDto, UserRolesCriteria>(MemberList.Destination).ReverseMap();
            CreateMap<UsersCriteriaDto, UsersCriteria>(MemberList.Destination).ReverseMap();
            CreateMap<ProjectManagersCriteriaDto, ProjectManagersCriteria>(MemberList.Destination).ReverseMap();
            CreateMap<PositionsCriteriaDto, PositionsCriteria>(MemberList.Destination).ReverseMap();

            CreateMap<CompaniesCriteriaDto, CompaniesCriteria>(MemberList.Destination).ReverseMap();
            CreateMap<DepartmentsCriteriaDto, DepartmentsCriteria>(MemberList.Destination).ReverseMap();

            CreateMap<PermissionsCriteriaDto, PermissionsCriteria>(MemberList.Destination).ReverseMap();
            CreateMap<RolePermissionsCriteriaDto, RolePermissionsCriteria>(MemberList.Destination).ReverseMap();
            CreateMap<RolesCriteriaDto, RolesCriteria>(MemberList.Destination).ReverseMap();

            CreateMap<JobsCriteriaDto, JobsCriteria>(MemberList.Destination).ReverseMap();
            CreateMap<ModulesCriteriaDto, ModulesCriteria>(MemberList.Destination).ReverseMap();

            CreateMap<TimesheetsCriteriaDto, TimesheetsCriteria>(MemberList.Destination).ReverseMap();
            CreateMap<TimesheetOverduesCriteriaDto, TimesheetOverduesCriteria>(MemberList.Destination).ReverseMap();
            CreateMap<TimeoffsCriteriaDto, TimeoffsCriteria>(MemberList.Destination).ReverseMap();

            CreateMap<TimeoffRangesCriteriaDto, TimeoffRangesCriteria>(MemberList.Destination).ReverseMap();

            CreateMap<ProjectClientPurchaseOrderCriteriaDto, ProjectClientPurchaseOrderCriteria>(MemberList.Destination).ReverseMap();
            CreateMap<ProjectClientContractCriteriaDto, ProjectClientContractCriteria>(MemberList.Destination).ReverseMap();

            CreateMap<ProcurementsCriteriaDto, ProcurementsCriteria>(MemberList.Destination)
                .ForMember(
                    destination => destination.EntityIds,
                    opt => opt.MapFrom(source => source.EntityId.HasValue ? new List<Guid>() { source.EntityId.Value } : null))
                .ReverseMap();
            CreateMap<EntityModuleApprovalPathsCriteriaDto, EntityModuleApprovalPathsCriteria>(MemberList.Destination).ReverseMap();
        }
    }
}
