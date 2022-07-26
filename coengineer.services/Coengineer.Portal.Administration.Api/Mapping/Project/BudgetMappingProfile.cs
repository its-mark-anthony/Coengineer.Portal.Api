using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.Api
{
    public class BudgetMappingProfile : Profile
    {
        public BudgetMappingProfile()
        {
            CreateMap<ProjectBudget, ProjectBudgetDto>(MemberList.Destination)
                .ForMember(
                    destination => destination.Budgets,
                    opt => opt.Ignore())
                .ForMember(
                    destination => destination.TaskId,
                    opt => opt.MapFrom(source => source.Task != null ? source.Task.Id : System.Guid.Empty))
                .ReverseMap();
            
            CreateMap<ProjectBudgetCreateDto, ProjectBudget>(MemberList.Destination).ReverseMap();
            CreateMap<ProjectBudgetUpdateDto, ProjectBudget>(MemberList.Destination).ReverseMap();
            CreateMap<ProjectBudget, ProjectTask>(MemberList.Destination).ReverseMap();

            CreateMap<ProjectBudgetCreateDto, ProjectBudgetCreateCommandModel>(MemberList.Destination);
            CreateMap<ProjectBudgetUpdateDto, ProjectBudgetUpdateCommandModel>(MemberList.Destination);
            CreateMap<ProjectBudgetDto, ProjectBudgetCloneCommandModel>(MemberList.Destination);
            CreateMap<ProjectBudgetCriteriaDto, ProjectBudgetListCriteria>(MemberList.Destination);

        }
    }
}
