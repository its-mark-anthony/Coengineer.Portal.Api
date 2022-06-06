using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface ICompanyCreateCommand :
        IDbCommand2<CompanyCreateCommandModel, IdResponseDto>
    { }

    public class CompanyCreateCommand :
        DbCommandBase2<CompanyCreateCommandModel, IdResponseDto>,
        ICompanyCreateCommand
    {
        private Company _createEntityRef;

        public CompanyCreateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _createEntityRef = new Company()
            {
                Name = _cmd.Name,
                Description = _cmd.Description,
            };

            await DbContext.AddAsync(_createEntityRef);
            _result.Id = _createEntityRef.Id;

            // Set Default Company Settings
            var context = (DbContext as AdministrationDbContext);
            var coreSettingsCategories = context.CoreSettingCategories
                .Include(categories => categories.CoreSettings)
                .AsNoTracking()
                .Where(category => category.EntityType == EntityType.Company)
                .AsEnumerable();

            if (coreSettingsCategories.IsNullOrEmpty())
            {
                var companySettingsRef = new List<CompanySetting>();
                foreach(var category in coreSettingsCategories)
                {
                    foreach (var coreSettings in category.CoreSettings)
                    {
                        companySettingsRef.Add(new CompanySetting()
                        {
                            CompanyId = _createEntityRef.Id,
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
            var context = (DbContext as AdministrationDbContext);
            var company = context.Companies
                .SingleOrDefault(p => p.Name == _cmd.Name);

            return !(company != null || string.IsNullOrWhiteSpace(_cmd.Name));
        }
    }

    public class CompanyCreateCommandModel
    {
        public string Name { get; set; }

        public string Description { get; set; }
    }
}
