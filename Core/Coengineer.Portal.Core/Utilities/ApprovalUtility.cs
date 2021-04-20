using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class ApprovalUtility
    {
        public static IEnumerable<PermissionCode> ApproverPermissionCodes
        {
            get
            {
                return new[]
                {
                    PermissionCode.ApproverView,
                    PermissionCode.ApproverEdit,
                    PermissionCode.TimesheetManage,
                    PermissionCode.TimeOffManage
                };
            }
        }
    }
}
