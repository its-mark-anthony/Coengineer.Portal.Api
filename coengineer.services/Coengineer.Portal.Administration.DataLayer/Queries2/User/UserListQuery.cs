using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IUserListQuery :
        IDbQuery2<UserDto, UserListCriteria>
    { }

    public class UserListQuery :
        DbQueryBase2<UserDto, UserListCriteria>,
        IUserListQuery
    {

        public UserListQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<UserDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.Users
                .Include(user => user.Company)
                .Include(user => user.Position)
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    user => user.Id.Equals(_criteria.Id))
                .ConditionalWhere(() => !_criteria.Ids.IsNullOrEmpty(),
                    user => _criteria.Ids.Contains(user.Id))
                .ConditionalWhereContains(
                    (() => !string.IsNullOrWhiteSpace(_criteria.Email),
                        _criteria.Email, user => user.Email),
                    (() => !string.IsNullOrWhiteSpace(_criteria.UserName),
                        _criteria.UserName, user => user.FirstName),
                    (() => !string.IsNullOrWhiteSpace(_criteria.UserName),
                        _criteria.UserName, user => user.LastName),
                    (() => !string.IsNullOrWhiteSpace(_criteria.CompanyName),
                        _criteria.CompanyName, user => user.Company.Name),
                    (() => !string.IsNullOrWhiteSpace(_criteria.PositionName),
                        _criteria.PositionName, user => user.Position.Name))
                .ConditionalWhere(() => !_criteria.Emails.IsNullOrEmpty(),
                    user => _criteria.Emails.Contains(user.Email))
                .AsNoTracking()
                .WherePropertyExists(_criteria.IsActive,
                    (source => source.IsActive, target => target));

            // Obtain only those available for approvers
            if (_criteria.AvailableForApprover)
            {
                var approverUserIdsQuery = context.Approvers
                    .Select(approver => approver.UserId);
                query = query.Where(user => !approverUserIdsQuery.Contains(user.Id));
            }

            return query.Select(user => new UserDto
            {
                Id = user.Id,
                EmployeeId = user.EmployeeId,
                FirstName = user.FirstName,
                MiddleName = user.MiddleName,
                LastName = user.LastName,
                Email = user.Email,
                MobilePhone = user.MobilePhone,
                TimeZone = user.TimeZone,
                CompanyName = user.Company.Name,
                PositionName = user.Position.Name,
                IsActive = user.IsActive,
                LastLoginOn = user.LastLoginOn,
                CompanyId = user.CompanyId,
            });
        }
    }

    public class UserListCriteria : BaseFilterCriteria
    {
        public string UserName { get; set; }

        public bool AvailableForApprover { get; set; }

        public string Email { get; set; }

        public string CompanyName { get; set; }

        public string PositionName { get; set; }

        public IEnumerable<bool> IsActive { get; set; }

        public IEnumerable<string> Emails { get; set; }
    }
}
