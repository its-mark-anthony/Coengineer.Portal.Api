using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Project.DataLayer;

namespace Coengineer.Portal.Project.Api
{
    public class BudgetMappingProfile : Profile
    {
        public BudgetMappingProfile()
        {
            CreateMap<ProjectBudget, ProjectBudgetDto>(MemberList.Destination).ReverseMap();
            CreateMap<ProjectBudget, ProjectBudgetCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<ProjectBudget, ProjectBudgetUpdateDto>(MemberList.Destination).ReverseMap();

            CreateMap<BudgetEntries, BudgetEntryDto>(MemberList.Destination).ReverseMap();
            CreateMap<BudgetEntries, BudgetEntryCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<BudgetEntries, BudgetEntryUpdateDto>(MemberList.Destination).ReverseMap();

            CreateMap<BudgetEntryForecast, BudgetEntryForecastDto>(MemberList.Destination).ReverseMap();
            CreateMap<BudgetEntryForecast, BudgetEntryForecastCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<BudgetEntryForecast, BudgetEntryForecastUpdateDto>(MemberList.Destination).ReverseMap();
        }
    }
}