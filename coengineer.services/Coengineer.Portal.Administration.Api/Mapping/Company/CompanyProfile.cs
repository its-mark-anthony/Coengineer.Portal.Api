using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Administration.DataLayer;

namespace Coengineer.Portal.Administration.Api
{
    public class CompanyProfile : Profile
    {
        public CompanyProfile()
        {
            CreateMap<CompaniesCriteriaDto, CompaniesListCriteria>(MemberList.Destination);
            CreateMap<CompanyCreateDto, CompanyCreateCommandModel>(MemberList.Destination);
        }
    }
}
