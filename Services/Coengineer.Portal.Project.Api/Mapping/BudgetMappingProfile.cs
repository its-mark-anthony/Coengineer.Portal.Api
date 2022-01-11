using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Project.DataLayer;

namespace Coengineer.Portal.Project.Api
{
    public class BudgetMappingProfile : Profile
    {
        public BudgetMappingProfile()
        {
            CreateMap<Budget, ProjectBudgetDto>(MemberList.Destination).ReverseMap();
            CreateMap<Budget, ProjectBudgetCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<Budget, ProjectBudgetUpdateDto>(MemberList.Destination).ReverseMap();

            CreateMap<BudgetEntry, BudgetEntryDto>(MemberList.Destination).ReverseMap();
            CreateMap<BudgetEntry, BudgetEntryCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<BudgetEntry, BudgetEntryUpdateDto>(MemberList.Destination).ReverseMap();

            CreateMap<BudgetEntryForecast, BudgetEntryForecastDto>(MemberList.Destination).ReverseMap();
            CreateMap<BudgetEntryForecast, BudgetEntryForecastCreateDto>(MemberList.Destination).ReverseMap();
            CreateMap<BudgetEntryForecast, BudgetEntryForecastUpdateDto>(MemberList.Destination).ReverseMap();
        }
    }
}