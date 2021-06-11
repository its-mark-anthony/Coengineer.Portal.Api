using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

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
                .ConditionalWhere(() => Criteria.Status.HasValue,
                    user => user.Status == Criteria.Status.Value)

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
                .ConditionalInclude(() => Criteria.IncludeSettings,
                    user => user.UserSettingCategories,
                    userSettingCategory => userSettingCategory.SettingCategory,
                    settingCategory => settingCategory.Settings)

                .AsNoTracking();

            // Obtain only those available for approvers
            if (Criteria.AvailableForApprover)
            {
                var approverUserIdsQuery = _context.Approvers
                    .Select(approver => approver.UserId);
                userQuery = userQuery.Where(user => !approverUserIdsQuery.Contains(user.Id));
            }

            if (Criteria.SortSettings)
            {
                userQuery = userQuery
                    .IncludeOrderByCollection(
                        new OrderByCollection<User, UserSettingCategory>(
                            SortOrder.Ascending,
                            entity => entity.UserSettingCategories,
                            property => property.SettingCategory.DisplayOrder));

                userQuery = userQuery
                    .AsEnumerable()
                    .Select(user =>
                    {
                        user.UserSettingCategories = user.UserSettingCategories.Select(userSettingCategory =>
                        {
                            userSettingCategory.SettingCategory.Settings = userSettingCategory.SettingCategory.Settings
                                .AsQueryable()
                                .IncludeOrderByCollection(
                                    new OrderByCollection<Setting>(
                                        SortOrder.Ascending,
                                        property => property.DisplayOrder))
                                .ToHashSet();

                            return userSettingCategory;
                        })
                        .ToHashSet();

                        return user;
                    })
                    .AsQueryable();
            }

            return await Task.Run(() => userQuery);
        }
    }
}
