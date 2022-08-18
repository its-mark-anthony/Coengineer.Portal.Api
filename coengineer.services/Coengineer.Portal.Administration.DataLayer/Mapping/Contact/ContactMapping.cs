using Coengineer.Portal.Models;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public static class ContactMapping
    {
        public static ContactDto MapToContactDto(Contact contact)
        {
            return contact == null ? null : new ContactDto
            {
                Id = contact.Id,
                Name = contact.Name,
                Type = contact.Type,
                ContactNumber = contact.ContactNumber,
                CompanyId = contact.CompanyId,
            };
        }
    }
}
