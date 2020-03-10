using Coengineer.Portal.Shared;
using System.Collections.Generic;

namespace Coengineer.Portal.Core
{
    public class DbResult<TResult>
    {
        public CommandStatus Status { get; set; }
        public TResult Result { get; set; }
        public int TotalCount { get; set; }
        public string ErrorMessage { get; set; }

        public bool Succeeded => Status == CommandStatus.Success;
        public bool Failed => !Succeeded;

        public static DbResult<TResult> Success(TResult result, int? totalCount = null)
        {
            var recordCount = typeof(TResult).IsArray ?
                (result as List<TResult>).Count :
                result.Equals(null) ? 0 : 1;

            return new DbResult<TResult>()
            {
                Status = CommandStatus.Success,
                Result = result,
                TotalCount = totalCount ?? recordCount,
                ErrorMessage = null
            };
        }

        public static DbResult<TResult> Error(string message, CommandStatus status = CommandStatus.Error)
        {
            return new DbResult<TResult>()
            {
                Status = status,
                Result = default,
                TotalCount = 0,
                ErrorMessage = message
            };
        }
    }
}
