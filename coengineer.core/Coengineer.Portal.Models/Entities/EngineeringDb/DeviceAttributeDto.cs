namespace Coengineer.Portal.Models
{
    public class DeviceAttributeDto : EntityBaseDto
    {
        public string CalibratedRangeMin { get; set; }

        public string CalibratedRangeMax { get; set; }

        public string CrUnits { get; set; }

        public string ProcessRangeMin { get; set; }

        public string ProcessRangeMax { get; set; }

        public string PrUnits { get; set; }
    }
}
