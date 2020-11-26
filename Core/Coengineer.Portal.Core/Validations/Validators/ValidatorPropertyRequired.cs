using System;
using System.Reflection;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class ValidatorPropertyRequired : IApiValidator
    {
        public ApiValidationResult ValidateProperty<TEntity>(TEntity targetEntity, PropertyInfo propertyInfo)
        {
            var propertyValue = propertyInfo.GetValue(targetEntity);
            var propertyType = propertyValue.GetType();

            if (propertyType.IsEnum)
            {
                var isFound = Enum.TryParse(propertyValue.GetType(), ApiConstants.EnumNone, out var noneEnum);
                if (isFound)
                {
                    if (!Equals(propertyValue, noneEnum)) return null;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                if (!Equals(propertyValue, null) && !Equals(propertyValue, Guid.Empty) && !Equals(propertyValue, string.Empty)) return null;
            }

            var validationResult = new ApiValidationResult()
            {
                IsSuccessful = false,
                ErrorMessage = Resource.GetString(CoreResource.PropertyRequiredError, propertyInfo.Name.ToCamelCase())
            };
            return validationResult;
        }
    }
}
