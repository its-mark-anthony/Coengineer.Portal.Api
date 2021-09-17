using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq.Expressions;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Core
{
    public abstract class ExpressionOperatorFactory<TEntity>
    {
        public abstract IExpressionOperator<TEntity> CreateFactoryInstance(IList<KeyValuePair<string, object>> rawObjects);

        protected MemberExpression GetMemberExpression(ParameterExpression parameter, string propName)
        {
            if (string.IsNullOrEmpty(propName)) return null;

            var propertiesName = propName.Split('.');

            return (propertiesName.Length == 2) ?
                Expression.Property(Expression.Property(parameter, propertiesName[0]), propertiesName[1]) :
                Expression.Property(parameter, propName);
        }

        protected PropertyDescriptor GetProperty(PropertyDescriptorCollection props, string fieldName, bool ignoreCase)
        {
            if (!fieldName.Contains('.'))
                return props.Find(fieldName, ignoreCase);

            var fieldNameProperty = fieldName.Split('.');
            return props.Find(fieldNameProperty[0], ignoreCase).GetChildProperties().Find(fieldNameProperty[1], ignoreCase);
        }

        protected IList<ExpressionOperatorProperty> CreateExpressionProperties(IList<KeyValuePair<string, object>> rawObjects)
        {
            if (Equals(rawObjects, null)) return null;
            var operatorProperties = new List<ExpressionOperatorProperty>();

            foreach (var rawObject in rawObjects)
            {
                var propertyName = rawObject.Key.ToPascalCase();
                var propertyInfo = typeof(TEntity).GetProperty(propertyName);
                if (Equals(propertyInfo, null)) continue;

                var expressionParameter = Expression.Parameter(typeof(TEntity), "entity");
                var expressionMember = GetMemberExpression(expressionParameter, propertyName);

                var propertyValue = CommonUtility.ConvertDataByType<object>(
                    propertyInfo.PropertyType, rawObject.Value);
                if (Equals(propertyValue, null)) continue;

                operatorProperties.Add(new ExpressionOperatorProperty()
                {
                    ExpressionMember = expressionMember,
                    ExpressionParameter = expressionParameter,
                    PropertyInfo = propertyInfo,
                    PropertyValue = propertyValue
                });
            }
            return operatorProperties;
        }
    }
}
