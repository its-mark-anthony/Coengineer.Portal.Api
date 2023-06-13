using Coengineer.Portal.Idp.Shared;

namespace Coengineer.Portal.Idp.Models
{
    public class Error
    {
        public string Message { get; set; }

        public ErrorCode Code { get; set; }

        public Error(ErrorCode code, string message)
        {
            Code = code;
            Message = message;
        }
    }
}
