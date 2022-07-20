using Coengineer.Portal.Models;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public static class UserMapping
    {
        public static UserDto MapToUserDto(User user)
        {
            return user == null ? null : new UserDto
            {
                Id = user.Id,
                EmployeeId = user.EmployeeId,
                FirstName = user.FirstName,
                MiddleName = user.MiddleName,
                LastName = user.LastName,
                Email = user.Email,
                MobilePhone = user.MobilePhone,
                TimeZone = user.TimeZone,
                IsActive = user.IsActive,
                CompanyName = user.Company?.Name,
                PositionName = user.Position?.Name,
                LastLoginOn = user.LastLoginOn,
                CompanyId = user.Company?.Id,
            };
        }
    }
}
