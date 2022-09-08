using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public class DeviceTypeIo : DbEntityBase
    {
        public Guid DeviceTypeId { get; set; }

        public string IoType { get; set; }

        public string IoClassification { get; set; }

        public string IoDescription { get; set; }

        public DeviceType DeviceType { get; set; }
    }
}
