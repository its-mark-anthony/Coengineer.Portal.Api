using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public interface IReferenceDocumentCreateCommand :
        IDbCommand2<ReferenceDocumentCreateCommandModel, ReferenceDocument>
    { }

    public class ReferenceDocumentCreateCommand :
        DbCommandBase2<ReferenceDocumentCreateCommandModel, ReferenceDocument>,
        IReferenceDocumentCreateCommand
    {
        private ReferenceDocument _createEntityRef;

        public ReferenceDocumentCreateCommand(EngineeringDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _createEntityRef = new ReferenceDocument()
            {
                DocumentNumber = _cmd.DocumentNumber,
                ReferenceDocumentTypeId = _cmd.ReferenceDocumentTypeId
            };

            await DbContext.AddAsync(_createEntityRef);
            _result = _createEntityRef;
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as EngineeringDbContext);

            var referenceDocument = context.ReferenceDocuments
                .Where(p => p.ReferenceDocumentTypeId == _cmd.ReferenceDocumentTypeId
                    && p.DocumentNumber == _cmd.DocumentNumber)
                .ToList();

            return !(!referenceDocument.IsNullOrEmpty() || referenceDocument.Count != 0
                || _cmd.ReferenceDocumentTypeId.Equals(Guid.Empty)
                || string.IsNullOrWhiteSpace(_cmd.DocumentNumber));
        }
    }

    public class ReferenceDocumentCreateCommandModel
    {
        public string DocumentNumber { get; set; }

        public Guid ReferenceDocumentTypeId { get; set; }
    }
}
