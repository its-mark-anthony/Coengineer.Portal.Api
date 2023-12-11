using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Currency : DbEntityIdBase
    {
        public string Code { get; set; }
        public string NumCode { get; set; }
        public string Symbol { get; set; }
    }
}