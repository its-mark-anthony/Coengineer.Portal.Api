using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface ISettingCompanySaveCommand : 
        IDbCommand2<SettingCompanySaveCommandModel, IdResponseDto> { }

    public class SettingCompanySaveCommand : 
        DbCommandBase2<SettingCompanySaveCommandModel, IdResponseDto>,
        ISettingCompanySaveCommand
    {
        private SettingCompany _settingCompany;

        public SettingCompanySaveCommand(
            AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _settingCompany ??= new SettingCompany();

            _settingCompany.CompanyId = _cmd.CompanyId.Value;
            _settingCompany.Key = _cmd.Key;
            _settingCompany.Value = _cmd.Value;

            if (_settingCompany.Id != Guid.Empty)
                await Task.Run(() => { DbContext.Update(_settingCompany); });
            else
                await Task.Run(() => { DbContext.AddAsync(_settingCompany); });

            _result.Id = _settingCompany.Id;
        }

        protected override bool ValidateModel()
        {
            if (!_cmd.CompanyId.HasValue)
            {
                _errorMessages.Add($"CompanyId id is not set.");
                return false;
            }

            var context = (DbContext as AdministrationDbContext);
            _settingCompany = context.SettingCompanies
                .FirstOrDefault(gs => gs.CompanyId == _cmd.CompanyId);


            return true;
        }
    }

    public class SettingCompanySaveCommandModel
    {
        public Guid? CompanyId { get; set; }

        public string Key { get; set; }
        public SettingCompanyRefDto Value { get; set; }
    }
}