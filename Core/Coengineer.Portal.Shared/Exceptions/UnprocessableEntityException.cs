using System;
using System.Collections.Generic;
using System.Text;

namespace Coengineer.Portal.Shared
{
    public class UnprocessableEntityException : Exception
    {
        public string ErrorMessage { get; } = string.Empty;

        public UnprocessableEntityException(List<string> errors)
        {
            var stringBuilder = new StringBuilder();
            stringBuilder.AppendJoin(ApiConstants.ErrorMessageSeparator, errors);
            ErrorMessage = stringBuilder.ToString();
        }
    }
}
