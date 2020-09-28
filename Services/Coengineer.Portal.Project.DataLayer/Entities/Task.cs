using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Project.DataLayer
{
    public class Task : DbEntityBase
    {
        public string Name { get; set; }

        public int DisplayOrder { get; set; }

        public Guid ProjectId { get; set; }

        public Guid DepartmentId { get; set; }

        public Guid? ParentTaskId { get; set; }
    }
}
