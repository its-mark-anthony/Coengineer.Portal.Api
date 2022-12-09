using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class IoListDto : EntityBaseDto
    {
        public Guid ProjectId { get; set; }

        public string Package { get; set; }

        public string Plc { get; set; }

        public string Protocol { get; set; }

        public string ControlPanelNumber { get; set; }

        public string AssetId { get; set; }

        public string Type { get; set; }

        public string IoType { get; set; }

        public string SignalDescription { get; set; }

        public string AssetIo => $"{AssetId} {SignalDescription}";
    }
}
