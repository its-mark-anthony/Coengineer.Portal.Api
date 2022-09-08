using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface ISubsystemCreateCommand :
        IDbCommand2<SubsystemCreateCommandModel, SubsystemCode>
    { }

    public class SubsystemCreateCommand :
        DbCommandBase2<SubsystemCreateCommandModel, SubsystemCode>,
        ISubsystemCreateCommand
    {
        private SubsystemCode _createEntityRef;

        public SubsystemCreateCommand(EngineeringDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _createEntityRef = new SubsystemCode()
            {
                SystemId = _cmd.SystemId,
                Code = _cmd.Code
            };

            await DbContext.AddAsync(_createEntityRef);
            _result = _createEntityRef;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as EngineeringDbContext);

            var subsystemCode = context.SubsystemCodes
                .Where(p => p.SystemId == _cmd.SystemId
                    && p.Code == _cmd.Code)
                .ToList();

            return !(!subsystemCode.IsNullOrEmpty() || subsystemCode.Count != 0
                || string.IsNullOrWhiteSpace(_cmd.Code)
                || string.IsNullOrWhiteSpace(_cmd.Code));
        }
    }

    public class SubsystemCreateCommandModel
    {
        public Guid SystemId { get; set; }
        public string Code { get; set; }
    }
}
