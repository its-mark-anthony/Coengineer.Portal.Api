using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class PositionDto : EntityBaseDto
    {
        public string Name { get; set; }

        public PositionType Type { get; set; }
    }
}
