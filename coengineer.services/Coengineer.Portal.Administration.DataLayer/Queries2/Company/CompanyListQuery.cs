using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface ICompanyListQuery :
        IDbQuery2<CompanyDetailsDto, CompaniesListCriteria>
    { }

    public class CompanyListQuery :
        DbQueryBase2<CompanyDetailsDto, CompaniesListCriteria>,
        ICompanyListQuery
    {

        public CompanyListQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<CompanyDetailsDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.Companies
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    company => company.Id.Equals(_criteria.Id.Value))
                .AsNoTracking();

            return query.Select(entity => new CompanyDetailsDto
            {
                Id = entity.Id,
                Name = entity.Name,
            });
        }
    }

    public class CompaniesListCriteria : BaseFilterCriteria
    {
        public string Name { get; set; }
    }
}
