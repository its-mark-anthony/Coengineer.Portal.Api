using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Shared
{
    public class AccountAccessException : Exception
    {
        public List<string> errorMessages { get; } = new List<string>();

        public AccountAccessException(List<string> errors)
        {
            this.errorMessages = errors;
        }
    }
}
