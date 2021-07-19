using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetUsersQuery : DbQueryBase<User, UsersCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetUsersQuery(
            AdministrationDbContext context,
            Request<UsersCriteria> request)
                : base(request)
        {
            _context = context;
        }

        protected async override Task<IQueryable<User>> PerformQueryAsync()
        {
            var userQuery = _context.Users
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    user => user.Id.Equals(Criteria.Id))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(Criteria.Email),
                    user => user.Email.Equals(Criteria.Email))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(Criteria.UserName),
                    user => user.Email.Equals(Criteria.UserName))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(Criteria.FirstName),
                    user => user.FirstName.Equals(Criteria.FirstName))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(Criteria.MiddleName),
                    user => user.MiddleName.Equals(Criteria.MiddleName))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(Criteria.LastName),
                    user => user.LastName.Equals(Criteria.LastName))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(Criteria.MobilePhone),
                    user => user.MobilePhone.Equals(Criteria.MobilePhone))
                .ConditionalWhere(() => !Criteria.Ids.IsNullOrEmpty(),
                    user => Criteria.Ids.Contains(user.Id))
                .ConditionalWhere(() => !Criteria.Emails.IsNullOrEmpty(),
                    user => Criteria.Emails.Contains(user.Email))
                .ConditionalWhere(() => Criteria.IsActive.HasValue,
                    user => user.IsActive == Criteria.IsActive.Value)

                .ConditionalInclude(() => Criteria.IncludeCompany,
                    user => user.Company)
                .ConditionalInclude(() => Criteria.IncludeDepartment,
                    user => user.Department)
                .ConditionalInclude(() => Criteria.IncludePosition,
                    user => user.Position)
                .ConditionalInclude(() => Criteria.IncludeProjects,
                    user => user.UserProjects)
                .ConditionalInclude(() => Criteria.IncludeRoles && !Criteria.IncludePermissions,
                    user => user.UserRoles)
                .ConditionalInclude(() => Criteria.IncludeRoles && Criteria.IncludePermissions,
                    user => user.UserRoles,
                    userRole => userRole.Role,
                    role => role.RolePermissions,
                    rolePermission => rolePermission.Permission);

            // Obtain only those available for approvers
            if (Criteria.AvailableForApprover)
            {
                var approverUserIdsQuery = _context.Approvers
                    .Select(approver => approver.UserId);
                userQuery = userQuery.Where(user => !approverUserIdsQuery.Contains(user.Id));
            }

            return await Task.Run(() => userQuery);
        }
    }
}
