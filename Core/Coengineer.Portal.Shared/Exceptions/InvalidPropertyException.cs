using System;

namespace Coengineer.Portal.Shared
{
    public class InvalidPropertyException : Exception
    {
        public string ErrorMessage { get; } = string.Empty;

        public InvalidPropertyException(string propertyName)
        {
            ErrorMessage = $"Invalid property from object {propertyName}";
        }
    }
}
