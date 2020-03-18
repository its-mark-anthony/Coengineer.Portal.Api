using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Coengineer.Portal.Timesheet.Api
{
    public interface IEnvironmentSettings
    {
        #region Database
        string DbHost { get; }

        string DbPort { get; }

        string DbName { get; }

        string DbUser { get; }

        string DbPassword { get; }

        string DbPooling { get; }
        #endregion

        void LogSettings();
    }
}
