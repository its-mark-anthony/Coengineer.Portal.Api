using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface IStandNumberCreateCommand :
        IDbCommand2<StandNumberCreateCommandModel, StandNumber>
    { }

    public class StandNumberCreateCommand :
        DbCommandBase2<StandNumberCreateCommandModel, StandNumber>,
        IStandNumberCreateCommand
    {
        private StandNumber _createEntityRef;

        public StandNumberCreateCommand(EngineeringDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _createEntityRef = new StandNumber()
            {
                Stand = _cmd.Stand
            };

            await DbContext.AddAsync(_createEntityRef);
            _result = _createEntityRef;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as EngineeringDbContext);

            var standNumber = context.StandNumbers
                .Where(p => p.Stand == _cmd.Stand)
                .ToList();

            return !(!standNumber.IsNullOrEmpty() || standNumber.Count != 0
                || string.IsNullOrWhiteSpace(_cmd.Stand));
        }
    }

    public class StandNumberCreateCommandModel
    {
        public string Stand { get; set; }
    }
}
