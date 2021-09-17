using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coengineer.Portal.Shared
{
    public class RequestException : Exception
    {
        public ErrorCode Code { get; private set; }
        public List<string> Messages { get; } = new List<string>();

        public RequestException(params string[] errors)
        {
            Code = ErrorCode.BadRequest;
            Messages = new List<string>(errors);
        }

        public RequestException(ErrorCode code, params string[] errors)
        {
            Code = code;
            Messages = new List<string>(errors);
        }

        //public RequestException(IEnumerable<IdentityError> errors)
        //{
        //    Code = ErrorCode.BadRequest;
        //    new List<IdentityError>(errors).ForEach((identityError) =>
        //    {
        //        Messages.Add(identityError.Description);
        //    });
        //}

        //public RequestException(ErrorCode code, IEnumerable<IdentityError> errors)
        //{
        //    Code = code;
        //    new List<IdentityError>(errors).ForEach((identityError) =>
        //    {
        //        Messages.Add(identityError.Description);
        //    });
        //}
    }
}
