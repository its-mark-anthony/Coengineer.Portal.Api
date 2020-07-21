using System;

namespace Coengineer.Portal.Core
{
    [Obsolete("Call all microservices command with BypassQuery instead.")]
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public class BypassSecurityChainAttribute : Attribute
    {
    }
}
