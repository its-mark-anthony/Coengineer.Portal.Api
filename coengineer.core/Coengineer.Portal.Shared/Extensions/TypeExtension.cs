using System;

namespace Coengineer.Portal.Shared
{
    public static class TypeExtension
    {
        /// <summary>
        /// Returns true when type is nullable enumeration
        /// </summary>
        /// <param name="enumType">Type of property or field</param>
        public static bool IsNullableEnum(this Type enumType)
        {
            var nullableType = Nullable.GetUnderlyingType(enumType);
            return (nullableType != null) && nullableType.IsEnum;
        }

        public static Type GetUnderlyingType(this Type objectType)
        {
            return Nullable.GetUnderlyingType(objectType) ?? objectType;
        }
    }
}
