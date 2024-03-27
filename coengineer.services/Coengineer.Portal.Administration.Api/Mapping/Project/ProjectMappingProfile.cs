using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.Api
{
    public class ProjectMappingProfile : Profile
    {
        public ProjectMappingProfile()
        {
            CreateMap<ProjectsCriteriaDto, ProjectListCriteria>(MemberList.Destination)
                .ForMember(
                    destination => destination.ClientId,
                    opt => opt.MapFrom(source => source.CompanyId));

            CreateMap<ProjectCreateDto, ProjectCreateCommandModel>(MemberList.Destination);
            CreateMap<ProjectUpdateDto, ProjectUpdateCommandModel>(MemberList.Destination);
            CreateMap<ProjectCloneDto, ProjectCloneCommandModel>(MemberList.Destination);
            CreateMap<ProjectPatchDto, Project>(MemberList.Destination).ForPatchableMembers();

            CreateMap<ProjectCashflowCriteriaDto, ProjectCashflowQueryFilter>(MemberList.Destination);
            CreateMap<ProjectUtilisationCriteriaDto, ProjectUtilisationQueryFilter>(MemberList.Destination);
            CreateMap<ProjectRevenueCriteriaDto, ProjectRevenueQueryFilter>(MemberList.Destination);
            CreateMap<ProjectSummaryCriteriaDto, ProjectSummaryQueryFilter>(MemberList.Destination);
            CreateMap<ProjectIncomeSummaryFilterDto, ProjectIncomeSummaryQueryFilter>(MemberList.Destination);

            CreateMap<ProjectUserFavoritePatchDto, ProjectUserFavoritesSaveCommandModel>(MemberList.Destination);

        }
    }
}
