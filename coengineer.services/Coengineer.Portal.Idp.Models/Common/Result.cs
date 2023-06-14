using System.Collections.Generic;
using Coengineer.Portal.Idp.Shared;

namespace Coengineer.Portal.Idp.Models
{
    public class Result<TData>
    {
        public CommandStatus Status { get; set; }
        public TData Data { get; set; }
        public int TotalCount { get; set; }
        public string ErrorMessage { get; set; }

        public bool Succeeded => Status == CommandStatus.Success;
        public bool Failed => !Succeeded;

        public static Result<TData> Success(TData result, int? totalCount = null)
        {
            var recordCount = typeof(TData).IsArray ?
                (result as List<TData>).Count :
                result == null ? 0 : 1;

            return new Result<TData>()
            {
                Status = CommandStatus.Success,
                Data = result,
                TotalCount = totalCount ?? recordCount,
                ErrorMessage = null
            };
        }

        public static Result<TData> Error(string message, CommandStatus status = CommandStatus.Error)
        {
            return new Result<TData>()
            {
                Status = status,
                Data = default,
                TotalCount = 0,
                ErrorMessage = message
            };
        }
    }
}
