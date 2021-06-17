namespace Coengineer.Portal.Administration.DataLayer
{
    public static class EntityExtension
    {
        /// <summary>
        /// Generates the display name of the approver
        /// </summary>
        public static string GenerateDisplayName(this Approver approver)
        {
            return Equals(approver, null) ? string.Empty :
                approver?.User?.GenerateDisplayName();
        }

        /// <summary>
        /// Generates the display name of the user
        /// </summary>
        public static string GenerateDisplayName(this User user)
        {
            return Equals(user, null) ? string.Empty :
                $"{user?.FirstName} {user?.LastName}";
        }
    }
}
