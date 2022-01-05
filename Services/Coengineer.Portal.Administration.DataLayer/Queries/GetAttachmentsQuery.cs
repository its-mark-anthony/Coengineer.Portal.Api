using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GetAttachmentsQuery : DbQueryBase<Attachment, AttachmentsCriteria>
    {
        private readonly AdministrationDbContext _context;

        public GetAttachmentsQuery(
            AdministrationDbContext context,
            Request<AttachmentsCriteria> dbRequest)
                :base(context.UserContextService, dbRequest)
        {
            _context = context;
        }

        protected async override Task<IQueryable<Attachment>> PerformQueryAsync()
        {
            var query = _context.Attachments
                .ConditionalWhere(() => Criteria.Id.HasValue,
                    entity => entity.Id.Equals(Criteria.Id.Value))
                .ConditionalWhere(() => Criteria.EntityId.HasValue,
                    entity => entity.EntityId.Equals(Criteria.EntityId.Value))
                .ConditionalWhere(() => Criteria.EntityType.HasValue,
                    entity => entity.EntityType.Equals(Criteria.EntityType.Value))
                .WherePropertyExists(Criteria.Ids,
                    (entity => entity.Id, targetId => targetId));

            return await Task.Run(() => query);
        }
    }
}
