using System;
using System.Reflection;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;

namespace Coengineer.Portal.ApiClient
{
    public class ValidatorPropertyRequired : IApiValidator
    {
        public ApiValidationResult ValidateProperty<TEntity>(TEntity targetEntity, PropertyInfo propertyInfo)
        {
            var propertyValue = propertyInfo.GetValue(targetEntity);
            if (!Equals(propertyValue, null) && !Equals(propertyValue, Guid.Empty) && !Equals(propertyValue, string.Empty)) return null;

            var validationResult = new ApiValidationResult()
            {
                IsSuccessful = false,
                ErrorMessage = Resource.GetString(CoreResource.PropertyRequiredError, propertyInfo.Name.ToCamelCase())
            };
            return validationResult;
        }
    }
}
