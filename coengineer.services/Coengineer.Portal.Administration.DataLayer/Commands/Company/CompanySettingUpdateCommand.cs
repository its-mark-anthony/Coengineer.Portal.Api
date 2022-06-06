using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface ICompanySettingUpdateCommand :
        IDbCommand2<CompanySettingUpdateCommandModel, IdResponseDto>
    { }

    public class CompanySettingUpdateCommand :
        DbCommandBase2<CompanySettingUpdateCommandModel, IdResponseDto>,
        ICompanySettingUpdateCommand
    {
        private CompanySetting _companySetting;

        public CompanySettingUpdateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _companySetting ??= new CompanySetting();

            _companySetting.Value = _cmd.Value;
            _companySetting.CompanyId = _cmd.CompanyId;
            _companySetting.CoreSettingId = _cmd.SettingId;
            if (_companySetting.Id.Equals(Guid.Empty))
                await DbContext.AddAsync(_companySetting);
            else
                await Task.Run(() => DbContext.UpdateRange(_companySetting));

            _result.Id = _companySetting.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _companySetting = context.CompanySettings
                .SingleOrDefault(setting => setting.CoreSettingId == _cmd.SettingId &&
                setting.CompanyId == _cmd.CompanyId);

            var coreSettings = context.CoreSettings
                    .SingleOrDefault(setting => setting.Id == _cmd.SettingId);

            if (Equals(coreSettings, null))
                _errorMessages.Add($"No settings with core setting id {_cmd.SettingId} exist.");

            return !Equals(_cmd.SettingId, Guid.Empty);
        }
    }

    public class CompanySettingUpdateCommandModel
    {
        public Guid SettingId { get; set; }

        public Guid CompanyId { get; set; }

        public string Value { get; set; }
    }
}
