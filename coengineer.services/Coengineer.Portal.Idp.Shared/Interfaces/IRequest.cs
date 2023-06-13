using System;

namespace Coengineer.Portal.Idp.Shared
{
    public interface IRequest
    {
        Guid? Id { get; set; }

        string Keyword { get; set; }

        IPaging Paging { get; set; }
    }
}
