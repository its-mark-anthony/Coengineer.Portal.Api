using System;
using Coengineer.Portal.Idp.Shared;

namespace Coengineer.Portal.Idp.Models
{
    public abstract class Request : IRequest
    {
        public Guid? Id { get; set; }
        public string Keyword { get; set; }
        public IPaging Paging { get; set; }

        public Request(
            int pageIndex = ApiConstants.DefaultPageIndex,
            int pageSize = ApiConstants.DefaultPageSize)
        {
            Paging = new Paging(pageIndex, pageSize);
        }
    }
}
