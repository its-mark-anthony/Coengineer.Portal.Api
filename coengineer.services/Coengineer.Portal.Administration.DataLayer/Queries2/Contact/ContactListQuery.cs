using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IContactListQuery :
        IDbQuery2<ContactDto, ContactListCriteria>
    { }

    public class ContactListQuery :
        DbQueryBase2<ContactDto, ContactListCriteria>,
        IContactListQuery
    {

        public ContactListQuery(
            AdministrationDbContext dbContext)
            : base(dbContext)
        { }

        protected override IQueryable<ContactDto> BuildQuery()
        {
            var context = (DbContext as AdministrationDbContext);
            var query = context.Contacts
                .ConditionalWhere(() => _criteria.Id.HasValue,
                    contact => contact.Id.Equals(_criteria.Id))
                .ConditionalWhere(() => !_criteria.Ids.IsNullOrEmpty(),
                    contact => _criteria.Ids.Contains(contact.Id))
                .ConditionalWhereContains(
                    (() => !string.IsNullOrWhiteSpace(_criteria.Name),
                        _criteria.Name, contact => contact.Name))
                .ConditionalWhere(() => _criteria.Type.HasValue,
                    contact => _criteria.Type == contact.Type)
                .AsNoTracking();

            return query.Select(contact => ContactMapping.MapToContactDto(contact));
        }
    }

    public class ContactListCriteria : BaseFilterCriteria
    {
        public string Name { get; set; }

        public ContactOrigin? Type { get; set; }
    }
}
