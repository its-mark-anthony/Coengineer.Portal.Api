using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Project.DataLayer;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Project.Api
{
    public class BudgetMappingProfile : Profile
    {
        public BudgetMappingProfile()
        {
            CreateMap<Budget, ProjectBudgetDto>(MemberList.Destination)
                .ForMember(
                    destination => destination.Budgets,
                    opt => opt.Ignore())
                .ReverseMap();
            
            CreateMap<ProjectBudgetSaveItemDto, Budget>(MemberList.Destination).ReverseMap();

            CreateMap<ProjectBudgetCreateDto, Budget>(MemberList.Destination)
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

            CreateMap<ProjectBudgetUpdateDto, Budget>(MemberList.Destination).ReverseMap();
            CreateMap<Budget, Task>(MemberList.Destination).ReverseMap();
        }
    }
}
