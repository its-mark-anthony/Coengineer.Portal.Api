using System.Reflection;

namespace Coengineer.Portal.ApiClient
{
    public interface IApiValidator
    {
        ApiValidationResult ValidateProperty<TEntity>(TEntity targetEntity, PropertyInfo propertyInfo);
    }
}
