using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IReportOptionUserQuery :
        IDbQuery2<UserDto, ReportOptionUserCriteria>
    { }

    public class ReportOptionUserQuery :
        DbQueryBase2<UserDto, ReportOptionUserCriteria>,
        IReportOptionUserQuery
    {

        public ReportOptionUserQuery(AdministrationDbContext dbContext)
            : base(dbContext)
        {
        }

        protected override IQueryable<UserDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.Users.AsNoTracking()
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    user => user.Id.Equals(_criteria.Id))
                .ConditionalWhere(() => !_criteria.Ids.IsNullOrEmpty(),
                    user => _criteria.Ids.Contains(user.Id));

            return query.Select(user => new UserDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
            });
        }
    }

    public class ReportOptionUserCriteria : BaseFilterCriteria
    {
    }
}
