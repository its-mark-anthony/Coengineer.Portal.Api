using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Project.DataLayer;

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
        }
    }
}
