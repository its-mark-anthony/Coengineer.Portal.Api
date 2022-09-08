using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface ISystemCreateCommand :
        IDbCommand2<SystemCreateCommandModel, SystemCode>
    { }

    public class SystemCreateCommand :
        DbCommandBase2<SystemCreateCommandModel, SystemCode>,
        ISystemCreateCommand
    {
        private SystemCode _createEntityRef;

        public SystemCreateCommand(EngineeringDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _createEntityRef = new SystemCode()
            {
                Code = _cmd.Code
            };

            await DbContext.AddAsync(_createEntityRef);
            _result = _createEntityRef;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as EngineeringDbContext);

            var subsystemCode = context.SubsystemCodes
                .Where(p => p.Code == _cmd.Code)
                .ToList();

            return !(!subsystemCode.IsNullOrEmpty() || subsystemCode.Count != 0
                || string.IsNullOrWhiteSpace(_cmd.Code));
        }
    }

    public class SystemCreateCommandModel
    {
        public string Code { get; set; }
    }
}
