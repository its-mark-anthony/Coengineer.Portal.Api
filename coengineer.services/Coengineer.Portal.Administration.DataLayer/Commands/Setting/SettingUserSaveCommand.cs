using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface ISettingUserSaveCommand : 
        IDbCommand2<SettingUserSaveCommandModel, IdResponseDto> { }

    public class SettingUserSaveCommand : 
        DbCommandBase2<SettingUserSaveCommandModel, IdResponseDto>,
        ISettingUserSaveCommand
    {
        private SettingUser _generalSettingUser;

        public SettingUserSaveCommand(
            AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _generalSettingUser ??= new SettingUser();

            _generalSettingUser.UserId = _cmd.UserId.Value;
            _generalSettingUser.Key = _cmd.Key;
            _generalSettingUser.Value = _cmd.Value;

            if (_generalSettingUser.Id != Guid.Empty)
                await Task.Run(() => { DbContext.Update(_generalSettingUser); });
            else
                await Task.Run(() => { DbContext.AddAsync(_generalSettingUser); });

            _result.Id = _generalSettingUser.Id;
        }

        protected override bool ValidateModel()
        {
            if (!_cmd.UserId.HasValue)
            {
                _errorMessages.Add($"User id is not set.");
                return false;
            }

            var context = (DbContext as AdministrationDbContext);
            _generalSettingUser = context.SettingUsers
                .FirstOrDefault(gs => gs.UserId == _cmd.UserId);


            return true;
        }
    }

    public class SettingUserSaveCommandModel
    {
        public Guid? UserId { get; set; }

        public string Key { get; set; }
        public SettingUserRefDto Value { get; set; }
    }
}