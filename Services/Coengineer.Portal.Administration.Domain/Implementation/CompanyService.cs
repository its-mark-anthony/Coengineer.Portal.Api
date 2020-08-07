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
            CompanyDetailsDto,
            CompanyCreateDto,
            CompanyUpdateDto>,
        ICompanyService
    {
        private readonly AdministrationDbContext _context;
        private readonly IMapper _mapper;

        public CompanyService(
            AdministrationDbContext context,
            IMapper mapper)
                : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
        }
    }
}
