using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Shared;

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
                .ReverseMap();
            
            CreateMap<ProjectBudgetCreateDto, ProjectBudget>(MemberList.Destination)
                .ForMember(
                    destination => destination.ValueUnit,
                    opt => opt.MapFrom(source => source.Type == BudgetType.Labor ? 
                        UnitOfValue.Hour : UnitOfValue.Amount))
                .ForMember(
                    destination => destination.CostRateUnit,
                    opt => opt.MapFrom(source => source.Type == BudgetType.Labor ?
                        UnitOfValue.Amount : UnitOfValue.Amount))
                .ForMember(
                    destination => destination.SellRateUnit,
                    opt => opt.MapFrom(source => source.Type == BudgetType.Labor ?
                        UnitOfValue.Amount : UnitOfValue.Percentage))
                .ReverseMap();

            CreateMap<ProjectBudgetUpdateDto, ProjectBudget>(MemberList.Destination).ReverseMap();
            CreateMap<ProjectBudget, ProjectTask>(MemberList.Destination).ReverseMap();
            CreateMap<ProjectBudgetSummary, ProjectBudgetSummaryDto>(MemberList.Destination).ReverseMap();
        }
    }
}
