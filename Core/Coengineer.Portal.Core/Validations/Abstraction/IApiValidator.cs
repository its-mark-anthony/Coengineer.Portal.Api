using System.Reflection;

namespace Coengineer.Portal.Core
{
    public interface IApiValidator
    {
        ApiValidationResult ValidateProperty<TEntity>(TEntity targetEntity, PropertyInfo propertyInfo);
    }
}
