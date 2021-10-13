using Coengineer.Portal.Core;

namespace CoEngineer.Portal.Administration.Domain.Test
{
    public interface IDataSeed
    {
        void CreateMockData(DbContextBase context);
    }
}
