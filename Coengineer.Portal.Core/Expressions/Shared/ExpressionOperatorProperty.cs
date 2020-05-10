using System.Linq.Expressions;
using System.Reflection;

namespace Coengineer.Portal.Core
{
    public class ExpressionOperatorProperty
    {
        public object PropertyValue { get; set; }

        public PropertyInfo PropertyInfo { get; set; }

        public MemberExpression ExpressionMember { get; set; }

        public ParameterExpression ExpressionParameter { get; set; }
    }
}
