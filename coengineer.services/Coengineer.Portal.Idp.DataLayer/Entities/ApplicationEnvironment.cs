using System;

namespace Coengineer.Portal.Idp.DataLayer
{
    public class ApplicationEnvironment : DbEntityIdBase
    {
        public Guid ApplicationId { get; set; }

        public virtual Application Application { get; set; }

        public string Environment { get; set; }

        public string AbsoluteUrl { get; set; }
    }
}
