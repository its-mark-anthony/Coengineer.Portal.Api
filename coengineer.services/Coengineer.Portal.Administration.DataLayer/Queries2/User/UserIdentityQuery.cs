using System;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IUserIdentityQuery :
        IDbQuery2<UserIdentityDto, UserIdentityCriteria>
    { }

    public class UserIdentityQuery :
        DbQueryBase2<UserIdentityDto, UserIdentityCriteria>,
        IUserIdentityQuery
    {

        public UserIdentityQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<UserIdentityDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.Users
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    user => user.Id.Equals(_criteria.Id))
                .ConditionalWhere(() => !_criteria.Ids.IsNullOrEmpty(),
                    user => _criteria.Ids.Contains(user.Id))
                .ConditionalWhere(() => !_criteria.Email.IsNullOrEmpty(),
                    user => _criteria.Email.Equals(user.Email))
                .ConditionalWhere(() => _criteria.CompanyId.HasValue,
                    user => _criteria.CompanyId.Equals(user.CompanyId))
                .AsNoTracking();

            return query.Select(user => new UserIdentityDto
            {
                UserId = user.Id,
                TenantId = UserContext.TenantId,
                CompanyId = UserContext.CompanyId,
                DepartmentId = user.DepartmentId.HasValue ? user.DepartmentId.Value : System.Guid.Empty,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                MobilePhone = user.MobilePhone,
                TimeZone = user.TimeZone,
                IsActive =  user.IsActive
            });
        }
    }

    public class UserIdentityCriteria : BaseFilterCriteria
    {
        public string Email { get; set; }

        public Guid? CompanyId { get; set; }
    }
}
