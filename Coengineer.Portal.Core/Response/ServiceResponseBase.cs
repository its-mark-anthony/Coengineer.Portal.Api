using Coengineer.Portal.Shared;
using System.Collections.Generic;

namespace Coengineer.Portal.Core
{
    public class ServiceResponseBase
    {
        public ResponseStatusCode StatusCode { get; set; }

        public List<ErrorBase> Errors { get; set; } = new List<ErrorBase>();

        public bool IsSuccessful => Errors.Count == 0;
    }
}
