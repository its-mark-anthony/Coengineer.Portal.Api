using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Coengineer.Portal.Core
{
    public static class CriteriaExtension
    {
        public static string ToQueryParameter<TCriteria>(this TCriteria criteria)
        {
            var queryString = new StringBuilder();
            var values = criteria.GetType().GetProperties()
                .Where(prop => prop.GetValue(criteria, null) != null)
                .Select(prop => ConvertToQueryParameter(prop, criteria));

            return values.IsNullOrEmpty() ? string.Empty : $"?{string.Join("&", values)}";
        }

        private static string ConvertToQueryParameter(PropertyInfo property, object obj)
        {
            if (property.PropertyType != typeof(string) && typeof(IEnumerable).IsAssignableFrom(property.PropertyType))
            {
                var objList = (IList)(property.GetValue(obj));

                var values = new List<string>();
                foreach (var item in objList)
                    values.Add($"{ property.Name }={item}");

                return string.Join("&", values);
            }
            else if (property.PropertyType == typeof(Paging) ||
                     property.PropertyType == typeof(DateOnlyRange) ||
                     property.PropertyType == typeof(Sorting))
            {
                var classProps = property.PropertyType.GetProperties();
                var classObj = property.GetValue(obj);

                var values = new List<string>();
                foreach (var prop in classProps)
                    values.Add($"{ property.Name }.{ prop.Name }={prop.GetValue(classObj)}");

                return string.Join("&", values);
            }
            else
                return $"{ property.Name }={property.GetValue(obj)}";
        }
    }
}
