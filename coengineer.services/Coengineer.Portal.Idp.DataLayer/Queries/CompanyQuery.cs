using System;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Idp.Models;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Idp.DataLayer.Queries
{
    public interface ICompanyQuery :
        IDbQuery2<AuthCompanyDto, CompanyQueryFilter>
    { }

    public class CompanyQuery :
        DbQueryBase2<AuthCompanyDto, CompanyQueryFilter>,
        ICompanyQuery
    {
        public CompanyQuery(AuthDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<AuthCompanyDto> BuildQuery()
        {
            var context = (DbContext as AuthDbContext);

            var query = context.Companies
                .Where(c => _criteria.ShowAll.HasValue ? _criteria.ShowAll.Value :
                    c.TenantId == (_criteria.TenantId ?? UserContext.TenantId))
                .ConditionalWhere(() => _criteria.IsActive.HasValue,
                    c => c.IsActive == _criteria.IsActive)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    c => c.Id == _criteria.Id)

                .ConditionalWhereContains(
                    (() => !string.IsNullOrWhiteSpace(_criteria.Name),
                        _criteria.Name, c => c.Name),
                    (() => !string.IsNullOrWhiteSpace(_criteria.Code),
                        _criteria.Code, c => c.Code))
                .AsNoTracking();

            return query.Select(company => new AuthCompanyDto()
            {
                Id = company.Id,
                TenantId = company.TenantId,
                Code = company.Code,
                Name = company.Name,
                IsActive = company.IsActive
            });
        }
    }

    public class CompanyQueryFilter : BaseCriteria
    {
        // For tenant / administrator filtering
        public Guid? TenantId { get; set; }

        // For account registration
        public bool? ShowAll { get; set; }

        public string Name { get; set; }
        public string Code { get; set; }
        public bool? IsActive { get; set; }
    }
}

