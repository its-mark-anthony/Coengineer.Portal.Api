using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface IReferenceDocumentTypeCreateCommand :
        IDbCommand2<ReferenceDocumentTypeCreateCommandModel, ReferenceDocumentType>
    { }

    public class ReferenceDocumentTypeCreateCommand :
        DbCommandBase2<ReferenceDocumentTypeCreateCommandModel, ReferenceDocumentType>,
        IReferenceDocumentTypeCreateCommand
    {
        private ReferenceDocumentType _createEntityRef;

        public ReferenceDocumentTypeCreateCommand(EngineeringDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _createEntityRef = new ReferenceDocumentType()
            {
                Type = _cmd.Type
            };

            await DbContext.AddAsync(_createEntityRef);
            _result = _createEntityRef;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as EngineeringDbContext);

            var referenceDocumentType = context.ReferenceDocumentTypes
                .Where(p => p.Type == _cmd.Type)
                .ToList();

            return !(!referenceDocumentType.IsNullOrEmpty() || referenceDocumentType.Count != 0
                || string.IsNullOrWhiteSpace(_cmd.Type));
        }
    }

    public class ReferenceDocumentTypeCreateCommandModel
    {
        public string Type { get; set; }
    }
}
