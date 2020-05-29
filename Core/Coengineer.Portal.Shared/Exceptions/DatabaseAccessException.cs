using System;

namespace Coengineer.Portal.Shared
{
    public class DatabaseAccessException : Exception
    {
        public string ErrorMessage { get; }
        public CommandStatus Status { get; }

        public DatabaseAccessException(CommandStatus status, string message)
        {
            ErrorMessage = message;
            Status = status;
        }
    }
}
