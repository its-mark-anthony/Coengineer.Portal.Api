namespace Coengineer.Portal.Core
{
    public interface IUserContext
    {
        string UserAssignedId { get; set; }

        string FirstName { get; set; }

        string LastName { get; set; }

        string Email { get; set; }

        string MobilePhone { get; set; }

        string TimeZone { get; set; }
    }
}
