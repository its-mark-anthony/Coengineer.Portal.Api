using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IUserUpdateCommand : 
        IDbCommand2<UserUpdateCommandModel, IdResponseDto> { }

    public class UserUpdateCommand : 
        DbCommandBase2<UserUpdateCommandModel, IdResponseDto>,
        IUserUpdateCommand
    {
        private User _user;

        public UserUpdateCommand(AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _user.EmployeeId = _cmd.EmployeeId;
            _user.FirstName = _cmd.FirstName;
            _user.MiddleName = _cmd.MiddleName;
            _user.LastName = _cmd.LastName;
            _user.Email = _cmd.Email;
            _user.MobilePhone = _cmd.MobilePhone;
            _user.TimeZone = _cmd.TimeZone;
            _user.CompanyId = _cmd.CompanyId;
            _user.DepartmentId = _cmd.DepartmentId;
            _user.PositionId = _cmd.PositionId;

            await Task.Run(() => DbContext.UpdateRange(_user));
            _result.Id = _user.Id;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            _user = context.Users
                .SingleOrDefault(user => user.Id == _cmd.UserId);

            return !Equals(_user, null) &&
                !Equals(_cmd.UserId, Guid.Empty);
        }
    }

    public class UserUpdateCommandModel
    {
        public Guid UserId { get; set; }

        public string EmployeeId { get; set; }

        public string FirstName { get; set; }

        public string MiddleName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string MobilePhone { get; set; }

        public string TimeZone { get; set; }

        public Guid CompanyId { get; set; }

        public Guid DepartmentId { get; set; }

        public Guid PositionId { get; set; }
    }
}
