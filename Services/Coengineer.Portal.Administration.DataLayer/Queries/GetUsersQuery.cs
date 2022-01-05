using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetUsersQuery : DbQueryBase<User, UsersCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetUsersQuery(
            AdministrationDbContext context,
            Request<UsersCriteria> request)
                : base(context.UserContextService, request)
        {
            _context = context;
        }

        protected async override Task<IQueryable<User>> PerformQueryAsync()
        {
            var userQuery = _context.Users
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
                    rolePermission => rolePermission.Permission)
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    user => user.Id.Equals(Criteria.Id))
                .ConditionalWhere(() => !Criteria.Ids.IsNullOrEmpty(),
                    user => Criteria.Ids.Contains(user.Id))
                .ConditionalWhereContains(
                    (() => !string.IsNullOrWhiteSpace(Criteria.Email),
                        Criteria.Email,user => user.Email),
                    (() => !string.IsNullOrWhiteSpace(Criteria.UserName),
                        Criteria.UserName, user => user.FirstName),
                    (() => !string.IsNullOrWhiteSpace(Criteria.UserName),
                        Criteria.UserName, user => user.LastName),
                    (() => !string.IsNullOrWhiteSpace(Criteria.CompanyName) && Criteria.IncludeCompany,
                        Criteria.CompanyName, user => user.Company.Name),
                    (() => !string.IsNullOrWhiteSpace(Criteria.PositionName) && Criteria.IncludePosition,
                        Criteria.PositionName, user => user.Position.Name))
                .ConditionalWhere(() => !Criteria.Emails.IsNullOrEmpty(),
                    user => Criteria.Emails.Contains(user.Email))
                //.ConditionalWhereContains(
                //    () => !string.IsNullOrWhiteSpace(Criteria.CompanyName) && Criteria.IncludeCompany,
                //        (Criteria.CompanyName, entity => entity.Company.Name))
                //.ConditionalWhereContains(
                //    () => !string.IsNullOrWhiteSpace(Criteria.PositionName) && Criteria.IncludePosition,
                //    (Criteria.PositionName, entity => entity.Position.Name))
                .WherePropertyExists(Criteria.IsActive,
                    (source => source.IsActive, target => target));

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
