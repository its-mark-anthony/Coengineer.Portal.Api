using System;

namespace Coengineer.Portal.Core
{
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public class BypassSecurityChainAttribute : Attribute
    {
    }
}
