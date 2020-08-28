namespace Coengineer.Portal.Core
{
    public interface IColumnOperator<TEntity>
    {
        dynamic GetValue(string columnName);
    }
}
