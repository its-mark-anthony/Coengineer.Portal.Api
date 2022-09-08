using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface IJunctionBoxNumberCreateCommand :
        IDbCommand2<JunctionBoxNumberCreateCommandModel, JunctionBoxNumber>
    { }

    public class JunctionBoxNumberCreateCommand :
        DbCommandBase2<JunctionBoxNumberCreateCommandModel, JunctionBoxNumber>,
        IJunctionBoxNumberCreateCommand
    {
        private JunctionBoxNumber _createEntityRef;

        public JunctionBoxNumberCreateCommand(EngineeringDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _createEntityRef = new JunctionBoxNumber()
            {
                Junction = _cmd.Junction
            };

            await DbContext.AddAsync(_createEntityRef);
            _result = _createEntityRef;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as EngineeringDbContext);

            var junctionBoxNumber = context.JunctionBoxNumbers
                .Where(p => p.Junction == _cmd.Junction)
                .ToList();

            return !(!junctionBoxNumber.IsNullOrEmpty() || junctionBoxNumber.Count != 0
                || string.IsNullOrWhiteSpace(_cmd.Junction));
        }
    }

    public class JunctionBoxNumberCreateCommandModel
    {
        public string Junction { get; set; }
    }
}
