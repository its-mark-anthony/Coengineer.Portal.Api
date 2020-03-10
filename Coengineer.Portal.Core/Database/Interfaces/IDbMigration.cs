using System;
using System.Collections.Generic;
using System.Text;

namespace Coengineer.Portal.Core
{
    public interface IDbMigration
    {
        void StartDbMigration();
    }
}
