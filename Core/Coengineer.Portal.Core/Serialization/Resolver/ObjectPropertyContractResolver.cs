using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Coengineer.Portal.Core
{
    public class ObjectPropertyContractResolver : DefaultContractResolver
    {
        protected override IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization)
        {
            IList<JsonProperty> list = base.CreateProperties(type, memberSerialization);

            // Replace the JSON property name with the object property name
            list.ToList().ForEach(property => property.PropertyName = 
                char.ToLowerInvariant(property.UnderlyingName[0]) + property.UnderlyingName.Substring(1));

            return list;
        }
    }
}
