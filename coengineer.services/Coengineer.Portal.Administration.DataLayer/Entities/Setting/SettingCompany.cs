using Coengineer.Portal.Core;
using System;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class SettingCompany : DbEntityIdBase
    {
        /* Company Id coming from authentication */
        public Guid CompanyId { get; set; }

        public string Key { get; set; }

        public object Value { get; set; }
    }
}
