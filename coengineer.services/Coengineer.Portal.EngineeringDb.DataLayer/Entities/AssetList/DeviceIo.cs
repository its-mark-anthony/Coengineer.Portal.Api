using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public class DeviceIo : DbEntityBase
    {
        public Guid DeviceId { get; set; }

        public string IoType { get; set; }

        public string IoClassification { get; set; }

        public string IoDescription { get; set; }

        public Device Device { get; set; }
    }
}
