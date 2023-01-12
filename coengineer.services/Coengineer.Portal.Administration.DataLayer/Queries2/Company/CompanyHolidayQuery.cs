using System;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface ICompanyHolidayQuery :
        IDbQuery2<CompanyHolidayDto, CompanyHolidayListCriteria>
    { }

    public class CompanyHolidayQuery :
        DbQueryBase2<CompanyHolidayDto, CompanyHolidayListCriteria>,
        ICompanyHolidayQuery
    {

        public CompanyHolidayQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<CompanyHolidayDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.CompanyHolidays
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    entity => entity.Id.Equals(_criteria.Id.Value))
                .ConditionalWhere(() => _criteria.CompanyId.HasValue,
                    entity => entity.CompanyId.Equals(_criteria.CompanyId.Value))
                .AsNoTracking();

            return query
                .Select(entity => new CompanyHolidayDto
                {
                    Id = entity.Id,
                    Date = entity.Date,
                    Description = entity.Description,
                });
        }
    }

    public class CompanyHolidayListCriteria : BaseFilterCriteria
    {
        public Guid? CompanyId { get; set; }
    }
}
