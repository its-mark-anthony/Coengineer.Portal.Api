using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetUsersQuery : DbQueryCollectionBase<User>
    {
        private readonly AdministrationDbContext _context;
        private readonly DbRequest<UsersCriteria> _request;
        private readonly UsersCriteria _criteria;

        public GetUsersQuery(
            AdministrationDbContext context,
            DbRequest<UsersCriteria> request)
        {
            _context = context;
            _request = request;
            _criteria = _request?.Criteria ?? new UsersCriteria();
        }

        protected async override Task<IQueryable<User>> PerformQueryAsync()
        {
            var userQuery = _context.Users
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    user => user.Id.Equals(_criteria.Id))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.Email),
                    user => user.Email.Equals(_criteria.Email))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.UserName),
                    user => user.Email.Equals(_criteria.UserName))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.FirstName),
                    user => user.FirstName.Equals(_criteria.FirstName))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.MiddleName),
                    user => user.MiddleName.Equals(_criteria.MiddleName))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.LastName),
                    user => user.LastName.Equals(_criteria.LastName))
                .ConditionalWhere(() => !string.IsNullOrWhiteSpace(_criteria.MobilePhone),
                    user => user.MobilePhone.Equals(_criteria.MobilePhone))
                .ConditionalWhere(() => !_criteria.Ids.IsNullOrEmpty(),
                    user => _criteria.Ids.Contains(user.Id))
                .ConditionalWhere(() => !_criteria.Emails.IsNullOrEmpty(),
                    user => _criteria.Emails.Contains(user.Email))

                .ConditionalInclude(() => _criteria.IncludeCompany,
                    user => user.Company)
                .ConditionalInclude(() => _criteria.IncludeDepartment,
                    user => user.Department)
                .ConditionalInclude(() => _criteria.IncludePosition,
                    user => user.Position)
                .ConditionalInclude(() => _criteria.IncludeProjects,
                    user => user.UserProjects)
                .ConditionalInclude(() => _criteria.IncludeRoles && !_criteria.IncludePermissions,
                    user => user.UserRoles)
                .ConditionalInclude(() => _criteria.IncludeRoles && _criteria.IncludePermissions,
                    user => user.UserRoles,
                    userRole => userRole.Role,
                    role => role.RolePermissions,
                    rolePermission => rolePermission.Permission)
                .ConditionalInclude(() => _criteria.IncludeSettings,
                    user => user.UserSettingCategories,
                    userSettingCategory => userSettingCategory.SettingCategory,
                    settingCategory => settingCategory.Settings)

                .AsNoTracking();

            // Obtain only those available for approvers
            if (_criteria.AvailableForApprover)
            {
                var approverUserIdsQuery = _context.Approvers
                    .Select(approver => approver.UserId);
                userQuery = userQuery.Where(user => !approverUserIdsQuery.Contains(user.Id));
            }

            if (_criteria.SortSettings)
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
                                        property => property.DisplayOrder));

                            return userSettingCategory;
                        });

                        return user;
                    })
                    .AsQueryable();
            }

            return await FilterEntitiesAsync(userQuery, _request);
        }
    }
}
