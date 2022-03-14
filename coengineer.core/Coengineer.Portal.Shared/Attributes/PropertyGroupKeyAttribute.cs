using System;

namespace Coengineer.Portal.Shared
{
    [AttributeUsage(AttributeTargets.Property, Inherited = false)]
    public class PropertyGroupKeyAttribute : Attribute
    {
        public string PropertyName { get; set; }

        public PropertyGroupKeyAttribute(string propertyName)
        {
            PropertyName = propertyName;
        }
    }
}
