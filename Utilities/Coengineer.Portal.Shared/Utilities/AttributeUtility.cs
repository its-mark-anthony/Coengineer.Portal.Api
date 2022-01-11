using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace Coengineer.Portal.Shared
{
    public static class AttributeUtility
    {
        /// <summary>
        /// Gets the attribute of the provided member field
        /// </summary>
        /// <param name="member">Member where the attribute is associated with</param>
        /// <param name="isRequired">Required flag</param>
        public static TAttribute GetAttribute<TAttribute>(this MemberInfo member, bool isRequired)
            where TAttribute : Attribute
        {
            if (member == null) return null;

            var attribute = member.GetCustomAttributes(typeof(TAttribute), false).SingleOrDefault();
            if (attribute == null && isRequired)
            {
                throw new ArgumentException(
                    string.Format(
                        CultureInfo.InvariantCulture,
                        "The {0} attribute must be defined on member {1}",
                        typeof(TAttribute).Name,
                        member.Name));
            }
            return (TAttribute)attribute;
        }

        /// <summary>
        /// Gets the property displayname
        /// </summary>
        /// <param name="propertyExpression">Property Expression</param>
        public static string GetPropertyDisplayName<TData>(Expression<Func<TData, object>> propertyExpression)
        {
            var memberInfo = propertyExpression.Body.GetPropertyInformation();
            if (memberInfo == null)
            {
                throw new ArgumentException(
                    "No property reference expression was found.",
                    "propertyExpression");
            }

            var nameAttribute = memberInfo.GetAttribute<DisplayNameAttribute>(false);
            if (nameAttribute == null)
            {
                return memberInfo.Name;
            }

            return nameAttribute.DisplayName;
        }

        /// <summary>
        /// Gets the property display name based on provided property information
        /// </summary>
        /// <param name="property">Property information where to extract the name</param>
        public static string GetPropertyDisplayName(PropertyInfo property)
        {
            if (property == null) { return string.Empty; }

            var nameAttribute = property.GetAttribute<DisplayNameAttribute>(false);
            return nameAttribute?.DisplayName ?? property.Name;
        }
    }
}
