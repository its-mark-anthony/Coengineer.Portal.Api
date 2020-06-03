using System.Reflection;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.ApiClient
{
    public class ValidatorPropertyNumeric : IApiValidator
    {
        public ApiValidationResult ValidateProperty<TEntity>(TEntity targetEntity, PropertyInfo propertyInfo)
        {
            var propertyValue = propertyInfo.GetValue(targetEntity);
            if (Equals(propertyValue, null) || Equals(propertyValue, default(int))) return null;

            var validationResult = new ApiValidationResult()
            {
                IsSuccessful = false,
                ErrorMessage = Resource.GetString(CoreResource.PropertyNumericError, propertyInfo.Name.ToCamelCase())
            };
            return validationResult;
        }
    }
}
