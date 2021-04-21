using Coengineer.Portal.Shared;
using System.Collections.Generic;

namespace Coengineer.Portal.Core
{
    public class ServiceResponseBase
    {
        public ResponseStatusCode StatusCode { get; set; }

        public List<Error> Errors { get; set; } = new List<Error>();

        public bool IsSuccessful => Errors.Count == 0;
    }
}
