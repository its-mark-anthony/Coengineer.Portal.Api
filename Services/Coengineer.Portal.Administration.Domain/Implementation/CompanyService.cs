using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration
{
    public class CompanyService
        : EntityServiceBase<AdministrationDbContext,
            Company,
            CompanyDto,
            CompanyDto,
            CompanyCreateDto,
            CompanyUpdateDto,
            CompaniesCriteria>, ICompanyService
    {
        public CompanyService(
            AdministrationDbContext context,
            IMapper mapper)
                : base(context, mapper) { }
    }
}
