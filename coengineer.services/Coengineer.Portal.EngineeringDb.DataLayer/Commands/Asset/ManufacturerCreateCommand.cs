using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface IManufacturerCreateCommand :
        IDbCommand2<ManufacturerCreateCommandModel, Manufacturer>
    { }

    public class ManufacturerCreateCommand :
        DbCommandBase2<ManufacturerCreateCommandModel, Manufacturer>,
        IManufacturerCreateCommand
    {
        private Manufacturer _createEntityRef;

        public ManufacturerCreateCommand(EngineeringDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _createEntityRef = new Manufacturer()
            {
                Name = _cmd.Name,
                Description = _cmd.Description
            };

            await DbContext.AddAsync(_createEntityRef);
            _result = _createEntityRef;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as EngineeringDbContext);

            var manufacturer = context.Manufacturers
                .Where(p => p.Name == _cmd.Name)
                .ToList();

            return !(!manufacturer.IsNullOrEmpty() || manufacturer.Count != 0
                || string.IsNullOrWhiteSpace(_cmd.Name));
        }
    }

    public class ManufacturerCreateCommandModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
