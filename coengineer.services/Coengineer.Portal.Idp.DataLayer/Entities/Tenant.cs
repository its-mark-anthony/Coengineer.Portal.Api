namespace Coengineer.Portal.Idp.DataLayer
{
    public class Tenant : DbEntityIdBase
    {
        public string Name { get; set; }

        public string NormalizedName { get; set; }

        public string Code { get; set; }
    }
}
