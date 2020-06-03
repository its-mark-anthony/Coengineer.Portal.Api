using System;
using System.Collections.Generic;
using System.Reflection;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public class ApiValidationManager
    {
        private readonly IDictionary<Type, ApiValidatorFactory> _validatorFactories;

        public ApiValidationManager()
        {
            _validatorFactories = new Dictionary<Type, ApiValidatorFactory>()
            {
                { typeof(PropertyRequiredAttribute), new ValidatorPropertyRequiredFactory() },
                { typeof(PropertyNumericAttribute), new ValidatorPropertyNumericFactory() }
            };
        }

        /// <summary>
        /// Initializes all the required validator factories
        /// </summary>
        /// <returns>Instance of the ApiValidationManager</returns>
        public static ApiValidationManager InitializeFactories() => new ApiValidationManager();


        /// <summary>
        /// Validates the property based on its attributes and return the validation result when it has issues
        /// </summary>
        /// <param name="propertyInfo">Property to be validated</param>
        public IList<ApiValidationResult> ValidateProperty<TEntity>(TEntity targetEntity, PropertyInfo propertyInfo)
        {
            var validationResults = new List<ApiValidationResult>();
            var propertyAttributes = propertyInfo.GetCustomAttributes();

            foreach (var propertyAttribute in propertyAttributes)
            {
                if (Equals(propertyAttribute, null)) continue;

                var propertyAttributeType = propertyAttribute.GetType();
                _validatorFactories.TryGetValue(propertyAttributeType, out var validatorFactory);
                if (Equals(validatorFactory, null)) continue;

                var validationResult = validatorFactory.CreateFactoryInstance()
                    .ValidateProperty(targetEntity, propertyInfo);
                var hasValidationError = !Equals(validationResult, null) && !validationResult.IsSuccessful;
                if (hasValidationError) validationResults.Add(validationResult);
            }
            return validationResults;
        }
    }
}
