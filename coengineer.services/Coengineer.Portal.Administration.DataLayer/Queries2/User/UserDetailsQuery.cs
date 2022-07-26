using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IUserDetailsQuery :
        IDbQuery2<UserDetailsDto, UserDetailsCriteria>
    { }

    public class UserDetailsQuery :
        DbQueryBase2<UserDetailsDto, UserDetailsCriteria>,
        IUserDetailsQuery
    {
        private readonly IMapper _mapper;

        public UserDetailsQuery(
            AdministrationDbContext dbContext,
            IMapper mapper)
            : base(dbContext)
        { _mapper = mapper; }

        protected override IQueryable<UserDetailsDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.Users
                .Include(user => user.Company)
                .Include(user => user.Department)
                .Include(user => user.Position)
                .Include(user => user.UserProjects)
                    .ThenInclude(userProject => userProject.Project)
                .Include(user => user.UserRoles)
                    .ThenInclude(userRole => userRole.Role)
                        .ThenInclude(role => role.RolePermissions)
                            .ThenInclude(rolePermission => rolePermission.Permission)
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

            return query
            .AsEnumerable()
            .Select(user => new UserDetailsDto
            {
                Id = user.Id,
                EmployeeId = user.EmployeeId,
                FirstName = user.FirstName,
                MiddleName = user.MiddleName,
                LastName = user.LastName,
                Email = user.Email,
                MobilePhone = user.MobilePhone,
                TimeZone = user.TimeZone,
                CompanyName = user.Company?.Name,
                PositionName = user.Position?.Name,
                IsActive = user.IsActive,
                LastLoginOn = user.LastLoginOn,
                Roles = _mapper.Map<List<RoleDto>>(user.UserRoles?
                    .Take(ApiConstants.MaximumDescendantsCount)
                    .Select(userRole => userRole.Role)),
                Company = CompanyMapping.MapToCompanyDto(user.Company),
                Department = _mapper.Map<DepartmentDto>(user.Department),
                Position = _mapper.Map<PositionDto>(user.Position),
                Projects = ProjectMapping.MapToProjectDtoList(user.UserProjects?
                    .GroupBy(entity => entity.ProjectId)
                    .Select(entity => entity.FirstOrDefault().Project))
            })
            .AsQueryable();
        }
    }

    public class UserDetailsCriteria : BaseFilterCriteria
    {
        public string UserName { get; set; }

        public string Email { get; set; }

        public string CompanyName { get; set; }

        public string PositionName { get; set; }

        public IEnumerable<bool> IsActive { get; set; }

        public IEnumerable<string> Emails { get; set; }

        public bool AvailableForApprover { get; set; }
    }
}
