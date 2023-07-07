using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IUserCreateCommand :
        IDbCommand2<UserCreateCommandModel, IdResponseDto>
    { }

    public class UserCreateCommand :
        DbCommandBase2<UserCreateCommandModel, IdResponseDto>,
        IUserCreateCommand
    {
        private User _createEntityRef;

        public UserCreateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _createEntityRef = new User()
            {
                EmployeeId = _cmd.EmployeeId,
                FirstName = _cmd.FirstName,
                MiddleName = _cmd.MiddleName,
                LastName = _cmd.LastName,
                Email = _cmd.Email,
                MobilePhone = _cmd.MobilePhone,
                TimeZone = _cmd.TimeZone,
                CompanyId = _cmd.CompanyId,
                DepartmentId = _cmd.DepartmentId,
                PositionId = _cmd.PositionId,
                Employment = new Employment() { Type = _cmd.EmploymentType },
                IsActive = false,
            };

            await DbContext.AddAsync(_createEntityRef);
            _result.Id = _createEntityRef.Id;

            // Set Default User Settings
            var context = (DbContext as AdministrationDbContext);
            var coreSettingsCategories = context.CoreSettingCategories
                .Include(categories => categories.CoreSettings)
                .AsNoTracking()
                .Where(category => category.EntityType == EntityType.User)
                .AsEnumerable();

            if (coreSettingsCategories.IsNullOrEmpty())
            {
                var companySettingsRef = new List<UserSetting>();
                foreach(var category in coreSettingsCategories)
                {
                    foreach (var coreSettings in category.CoreSettings)
                    {
                        companySettingsRef.Add(new UserSetting()
                        {
                            UserId = _createEntityRef.Id,
                            CoreSettingId = coreSettings.Id,
                            Value = coreSettings.DefaultValue
                        });
                    }
                }

                await DbContext.AddRangeAsync(companySettingsRef);
            }
        }

        protected override bool ValidateModel()
        {
            return !string.IsNullOrWhiteSpace(_cmd.FirstName);
        }
    }

    public class UserCreateCommandModel
    {
        public string EmployeeId { get; set; }

        public string FirstName { get; set; }

        public string MiddleName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string MobilePhone { get; set; }

        public string TimeZone { get; set; }

        public EmploymentType EmploymentType { get; set; } = EmploymentType.FullTime;

        public Guid CompanyId { get; set; }

        public Guid DepartmentId { get; set; }

        public Guid PositionId { get; set; }
    }
}
