using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IUserSettingUpdateCommand :
        IDbCommand2<UserSettingUpdateCommandModel, IdResponseDto>
    { }

    public class UserSettingUpdateCommand :
        DbCommandBase2<UserSettingUpdateCommandModel, IdResponseDto>,
        IUserSettingUpdateCommand
    {
        private UserSetting _userSetting;

        public UserSettingUpdateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _userSetting ??= new UserSetting();

            _userSetting.Value = _cmd.Value;
            _userSetting.UserId = _cmd.UserId;
            _userSetting.CoreSettingId = _cmd.SettingId;
            if (_userSetting.Id.Equals(Guid.Empty))
                await DbContext.AddAsync(_userSetting);
            else
                await Task.Run(() => DbContext.UpdateRange(_userSetting));

            _result.Id = _userSetting.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _userSetting = context.UserSettings
                .SingleOrDefault(setting => setting.CoreSettingId == _cmd.SettingId &&
                setting.UserId == _cmd.UserId);

            var coreSettings = context.CoreSettings
                .SingleOrDefault(setting => setting.Id == _cmd.SettingId);

            if (Equals(coreSettings, null))
                _errorMessages.Add($"No settings with core setting id {_cmd.SettingId} exist.");

            return !Equals(_cmd.SettingId, Guid.Empty);
        }
    }

    public class UserSettingUpdateCommandModel
    {
        public Guid SettingId { get; set; }

        public Guid UserId { get; set; }

        public string Value { get; set; }
    }
}
