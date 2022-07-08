using Coengineer.Portal.Core;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public class DeviceAttribute : DbEntityBase
    {
        public string CalibratedRangeMin { get; set; }

        public string CalibratedRangeMax { get; set; }

        public string CrUnits { get; set; }

        public string ProcessRangeMin { get; set; }

        public string ProcessRangeMax { get; set; }

        public string PrUnits { get; set; }

        public string FieldPanelNumber { get; set; }

        public string DpDpCoupler { get; set; }

        public string DpDaCoupler { get; set; }

        public string AfdHubNumber { get; set; }

        public string DpNodeAddress { get; set; }

        public string PaNodeAddress { get; set; }

        public string GsdType { get; set; }

        public string PlcNumber { get; set; }

        public string ControlPanelNumber { get; set; }

        public string RioRackNumber { get; set; }

        public string PlcSlotNumber { get; set; }

        public string ChannelNumber { get; set; }
    }
}
