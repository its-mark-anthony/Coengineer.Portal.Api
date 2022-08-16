using Coengineer.Portal.Core;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public class Tag : DbEntityBase
    {
        public string AssetName { get; set; }

        public string AssetDescription { get; set; }
    }
}
