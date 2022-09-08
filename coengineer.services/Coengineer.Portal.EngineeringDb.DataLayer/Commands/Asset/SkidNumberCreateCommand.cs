using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface ISkidNumberCreateCommand :
        IDbCommand2<SkidNumberCreateCommandModel, SkidNumber>
    { }

    public class SkidNumberCreateCommand :
        DbCommandBase2<SkidNumberCreateCommandModel, SkidNumber>,
        ISkidNumberCreateCommand
    {
        private SkidNumber _createEntityRef;

        public SkidNumberCreateCommand(EngineeringDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _createEntityRef = new SkidNumber()
            {
                Skid = _cmd.Skid
            };

            await DbContext.AddAsync(_createEntityRef);
            _result = _createEntityRef;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as EngineeringDbContext);

            var skidNumber = context.SkidNumbers
                .Where(p => p.Skid == _cmd.Skid)
                .ToList();

            return !(!skidNumber.IsNullOrEmpty() || skidNumber.Count != 0
                || string.IsNullOrWhiteSpace(_cmd.Skid));
        }
    }

    public class SkidNumberCreateCommandModel
    {
        public string Skid { get; set; }
    }
}
