using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Idp.Models;
using Coengineer.Portal.Idp.Models.Enums;
using Coengineer.Portal.Models;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Idp.DataLayer.Queries
{
    public interface IApplicationQuery :
        IDbQuery2<AuthApplicationDto, ApplicationQueryFilter>
    { }

    public class ApplicationQuery :
        DbQueryBase2<AuthApplicationDto, ApplicationQueryFilter>,
        IApplicationQuery
    {
        public ApplicationQuery(AuthDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<AuthApplicationDto> BuildQuery()
        {
            var context = (DbContext as AuthDbContext);

            var query = context.Applications
                .Include(a => a.Environments)

                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.Name),
                    a => a.Name == _criteria.Name)
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.NormalizedName),
                    a => a.NormalizedName == _criteria.NormalizedName)
                .ConditionalWhere(() => _criteria.TargetBits > 0,
                    a => _criteria.TargetBits.HasFlag(a.Code));

            return query.Select(a => new AuthApplicationDto()
            {
                Id = a.Id,
                Code = a.Code,
                Name = a.Name,
                NormalizedName = a.NormalizedName,
                Environments = a.Environments
                    .Select(e => new AuthApplicationEnvironmentDto()
                    {
                        AbsoluteUrl = e.AbsoluteUrl,
                        Environment = e.Environment
                    }).ToList()
            });
        }
    }

    public class ApplicationQueryFilter : BaseCriteria
    {
        public string Name { get; set; }
        public string NormalizedName { get; set; }
        public ApplicationBit TargetBits { get; set; }
    }
}

